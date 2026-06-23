using System.Text.Json;
using LandAggregator.Application.Geometry;
using LandAggregator.Domain.DataSets;
using LandAggregator.Domain.Parcels;
using LandAggregator.Domain.Zoning;
using LandAggregator.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NetTopologySuite.Features;
using NetTopologySuite.Geometries;
using NetTopologySuite.IO.Converters;

namespace LandAggregator.Infrastructure.Seeding;

/// <summary>
/// Idempotent seeding of fictional V0 data: zoning profiles, parcels (from GeoJSON 4326,
/// reprojected to 2154) and the adjacency graph. Safe to run multiple times.
/// </summary>
public sealed class DatabaseSeeder
{
    private const string SourceName = "Quartier Démonstration (données fictives)";
    private const string SourceVersion = "seed-v0.1.0";
    private const double AdjacencyToleranceMeters = 0.5d;

    private readonly AppDbContext _db;
    private readonly IGeometryService _geometry;
    private readonly ILogger<DatabaseSeeder> _logger;

    public DatabaseSeeder(AppDbContext db, IGeometryService geometry, ILogger<DatabaseSeeder> logger)
    {
        _db = db;
        _geometry = geometry;
        _logger = logger;
    }

    public async Task SeedAsync(CancellationToken ct)
    {
        var parcelsPath = LocateSeedFile("parcels.geojson");
        var zoningPath = LocateSeedFile("zoning-profiles.json");

        await SeedZoningAsync(zoningPath, ct);
        var dataSet = await EnsureDataSetVersionAsync(ct);
        var parcels = await SeedParcelsAsync(parcelsPath, dataSet, ct);
        await SeedAdjacencyAsync(parcels, dataSet, ct);

        dataSet.RecordCount = parcels.Count;
        dataSet.Status = DataSetVersionStatus.Published;
        await _db.SaveChangesAsync(ct);

        _logger.LogInformation("Seed terminé : {Count} parcelles, dataset {Version}.", parcels.Count, SourceVersion);
    }

    private async Task SeedZoningAsync(string path, CancellationToken ct)
    {
        var json = await File.ReadAllTextAsync(path, ct);
        var profiles = JsonSerializer.Deserialize<List<ZoningProfileSeed>>(json, JsonCamel)
                       ?? throw new InvalidOperationException("zoning-profiles.json est vide ou invalide.");

        var existing = await _db.ZoningProfiles.ToDictionaryAsync(z => z.ZoneCode, StringComparer.OrdinalIgnoreCase, ct);
        foreach (var p in profiles)
        {
            if (!existing.TryGetValue(p.ZoneCode, out var profile))
            {
                profile = new ZoningProfile { ZoneCode = p.ZoneCode };
                _db.ZoningProfiles.Add(profile);
            }

            profile.DisplayName = p.DisplayName;
            profile.UrbanPlanningScore = p.UrbanPlanningScore;
            profile.BuildableFloorAreaCoefficient = p.BuildableFloorAreaCoefficient;
            profile.IsFavorable = p.IsFavorable;
        }

        await _db.SaveChangesAsync(ct);
    }

    private async Task<DataSetVersion> EnsureDataSetVersionAsync(CancellationToken ct)
    {
        var dataSet = await _db.DataSetVersions.FirstOrDefaultAsync(
            d => d.SourceName == SourceName && d.SourceVersion == SourceVersion, ct);

        if (dataSet is null)
        {
            dataSet = new DataSetVersion
            {
                SourceName = SourceName,
                SourceVersion = SourceVersion,
                ImportedAt = DateTimeOffset.UtcNow,
                Status = DataSetVersionStatus.Imported,
                Notes = "Données strictement fictives à usage de démonstration V0."
            };
            _db.DataSetVersions.Add(dataSet);
            await _db.SaveChangesAsync(ct);
        }

        return dataSet;
    }

    private async Task<IReadOnlyList<Parcel>> SeedParcelsAsync(
        string path, DataSetVersion dataSet, CancellationToken ct)
    {
        var json = await File.ReadAllTextAsync(path, ct);
        var collection = JsonSerializer.Deserialize<FeatureCollection>(json, GeoJsonOptions)
                         ?? throw new InvalidOperationException("parcels.geojson est vide ou invalide.");

        var existing = await _db.Parcels.ToDictionaryAsync(p => p.CadastralReference, ct);
        var result = new List<Parcel>();

        foreach (var feature in collection)
        {
            var attributes = feature.Attributes;
            var reference = GetString(attributes, "cadastralReference")
                            ?? throw new InvalidOperationException("Une feature n'a pas de cadastralReference.");

            var geometry2154 = _geometry.ToLambert93(feature.Geometry);
            var area = _geometry.AreaSquareMeters(geometry2154);

            if (!existing.TryGetValue(reference, out var parcel))
            {
                parcel = new Parcel { CadastralReference = reference, DataSetVersionId = dataSet.Id };
                _db.Parcels.Add(parcel);
            }

            parcel.CityCode = GetString(attributes, "cityCode") ?? "00000";
            parcel.CityName = GetString(attributes, "cityName") ?? "Quartier Démonstration";
            parcel.Section = GetString(attributes, "section") ?? string.Empty;
            parcel.Number = GetString(attributes, "number") ?? string.Empty;
            parcel.Address = GetString(attributes, "address");
            parcel.ZoneCode = GetString(attributes, "zoneCode");
            parcel.CurrentBuildingFootprintSquareMeters = GetDecimal(attributes, "currentBuildingFootprintSquareMeters");
            parcel.Geometry = geometry2154;
            parcel.AreaSquareMeters = area;
            parcel.DataSetVersionId = dataSet.Id;
            parcel.UpdatedAt = DateTimeOffset.UtcNow;
            parcel.EnsureValid();

            result.Add(parcel);
        }

        await _db.SaveChangesAsync(ct);
        return result;
    }

    private async Task SeedAdjacencyAsync(
        IReadOnlyList<Parcel> parcels, DataSetVersion dataSet, CancellationToken ct)
    {
        // Recompute adjacency from scratch for this dataset (idempotent).
        var existing = await _db.ParcelRelations
            .Where(r => r.DataSetVersionId == dataSet.Id)
            .ToListAsync(ct);
        _db.ParcelRelations.RemoveRange(existing);

        for (var i = 0; i < parcels.Count; i++)
            for (var j = i + 1; j < parcels.Count; j++)
            {
                var a = parcels[i];
                var b = parcels[j];
                if (!a.Geometry.IsWithinDistance(b.Geometry, AdjacencyToleranceMeters))
                    continue;

                decimal? sharedBoundary = null;
                try
                {
                    var intersection = a.Geometry.Intersection(b.Geometry);
                    if (intersection is { IsEmpty: false } && intersection.Dimension == Dimension.Curve)
                        sharedBoundary = Math.Round((decimal)intersection.Length, 2, MidpointRounding.AwayFromZero);
                }
                catch
                {
                    // Robustness: a topology exception must not abort the whole seed.
                }

                _db.ParcelRelations.Add(ParcelRelation.Create(
                    a.Id, b.Id, ParcelRelationType.Adjacent, dataSet.Id, sharedBoundary));
            }

        await _db.SaveChangesAsync(ct);
    }

    private static readonly JsonSerializerOptions JsonCamel = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    private static readonly JsonSerializerOptions GeoJsonOptions = BuildGeoJsonOptions();

    private static JsonSerializerOptions BuildGeoJsonOptions()
    {
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        options.Converters.Add(new GeoJsonConverterFactory());
        return options;
    }

    private static string? GetString(IAttributesTable? attributes, string name)
        => attributes is not null && attributes.Exists(name)
            ? attributes.GetOptionalValue(name)?.ToString()
            : null;

    private static decimal? GetDecimal(IAttributesTable? attributes, string name)
    {
        if (attributes is null || !attributes.Exists(name))
            return null;
        var value = attributes.GetOptionalValue(name);
        return value is null ? null : Convert.ToDecimal(value, System.Globalization.CultureInfo.InvariantCulture);
    }

    private static string LocateSeedFile(string fileName)
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            var candidate = Path.Combine(directory.FullName, "data", "seed", fileName);
            if (File.Exists(candidate))
                return candidate;
            directory = directory.Parent;
        }

        throw new FileNotFoundException(
            $"Fichier de seed introuvable : data/seed/{fileName} (recherche depuis {AppContext.BaseDirectory}).");
    }

    private sealed record ZoningProfileSeed(
        string ZoneCode,
        string DisplayName,
        int UrbanPlanningScore,
        decimal BuildableFloorAreaCoefficient,
        bool IsFavorable);
}
