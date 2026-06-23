using System.Text.Json;
using LandAggregator.Application.Geometry;
using NetTopologySuite.Features;
using NetTopologySuite.IO.Converters;
using Xunit;

namespace LandAggregator.Application.Tests;

/// <summary>
/// Validates the committed seed file through the real geometry pipeline (GeoJSON 4326 ->
/// Lambert-93 -> area / adjacency). Runs without a database, so it guards seed quality in CI.
/// </summary>
public class SeedDataTests
{
    private readonly NtsGeometryService _geometry = new();

    [Fact]
    public void Seed_HasAtLeastTenParcels_WithExpectedZonesAndAreaRange()
    {
        var (collection, _) = LoadSeed();
        Assert.True(collection.Count >= 10, $"Au moins 10 parcelles attendues, trouvé {collection.Count}.");

        var zones = collection
            .Select(f => f.Attributes?.GetOptionalValue("zoneCode")?.ToString())
            .ToList();
        Assert.Contains("UA", zones);
        Assert.Contains("UB", zones);
        Assert.Contains("UC", zones);
        Assert.Contains(null, zones); // at least one UNKNOWN (null) zone

        foreach (var feature in collection)
        {
            var area = _geometry.AreaSquareMeters(_geometry.ToLambert93(feature.Geometry));
            Assert.InRange(area, 250m, 2100m); // fictional surfaces 300–2000 m² (rounding tolerance)
        }
    }

    [Fact]
    public void Seed_GridParcelsAreAdjacent_AndIsolatedParcelsAreNot()
    {
        var (_, parcels) = LoadSeed();

        var grid = parcels.Where(p => p.Reference.StartsWith("DEMO-000") || p.Reference == "DEMO-0009").ToList();
        var isolated = parcels.Where(p => p.Reference is "DEMO-0010" or "DEMO-0011").ToList();

        // Two adjacent grid cells (DEMO-0001 and DEMO-0002 share a column boundary).
        var p1 = parcels.Single(p => p.Reference == "DEMO-0001");
        var p2 = parcels.Single(p => p.Reference == "DEMO-0002");
        var adjacentCheck = _geometry.CheckContiguity(new[]
        {
            new IdentifiedGeometry(Guid.NewGuid(), p1.Geometry),
            new IdentifiedGeometry(Guid.NewGuid(), p2.Geometry)
        });
        Assert.True(adjacentCheck.IsContiguous);

        // An isolated parcel breaks continuity when combined with a grid parcel.
        var isoCheck = _geometry.CheckContiguity(new[]
        {
            new IdentifiedGeometry(p1.Id, p1.Geometry),
            new IdentifiedGeometry(isolated[0].Id, isolated[0].Geometry)
        });
        Assert.False(isoCheck.IsContiguous);
        Assert.Contains(isolated[0].Id, isoCheck.BreakingParcelIds);
    }

    private sealed record SeedParcel(Guid Id, string Reference, NetTopologySuite.Geometries.MultiPolygon Geometry);

    private (FeatureCollection Collection, List<SeedParcel> Parcels) LoadSeed()
    {
        var path = LocateSeed();
        var json = File.ReadAllText(path);
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        options.Converters.Add(new GeoJsonConverterFactory());
        var collection = JsonSerializer.Deserialize<FeatureCollection>(json, options)!;

        var parcels = collection.Select(f => new SeedParcel(
            Guid.NewGuid(),
            f.Attributes!.GetOptionalValue("cadastralReference")!.ToString()!,
            _geometry.ToLambert93(f.Geometry))).ToList();

        return (collection, parcels);
    }

    private static string LocateSeed()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            var candidate = Path.Combine(dir.FullName, "data", "seed", "parcels.geojson");
            if (File.Exists(candidate))
                return candidate;
            dir = dir.Parent;
        }
        throw new FileNotFoundException("data/seed/parcels.geojson introuvable.");
    }
}
