using LandAggregator.Application.Common;
using LandAggregator.Application.Geometry;
using LandAggregator.Application.LandUnits;
using LandAggregator.Domain.Parcels;
using NetTopologySuite.Geometries;
using Xunit;

namespace LandAggregator.Application.Tests;

public class LandUnitServiceTests
{
    private static Parcel MakeParcel(MultiPolygon geometry, string reference, decimal area, string zone)
        => new()
        {
            CadastralReference = reference,
            CityCode = "00000",
            CityName = "Quartier Démonstration",
            Section = "AA",
            Number = reference,
            AreaSquareMeters = area,
            Geometry = geometry,
            ZoneCode = zone,
            DataSetVersionId = Guid.NewGuid()
        };

    private static LandUnitService BuildService(IEnumerable<Parcel> parcels)
    {
        var parcelRepo = new FakeParcelRepository(parcels);
        return new LandUnitService(
            new CreateLandUnitRequestValidator(),
            parcelRepo,
            new FakeLandUnitRepository(),
            new FakeScoreRepository(),
            new FakeFeasibilityRepository(),
            new FakeNoteRepository(),
            new NtsGeometryService(),
            new FakeUnitOfWork());
    }

    [Fact]
    public async Task CreateAsync_TwoAdjacentParcels_BuildsUnionAndTotalArea()
    {
        var a = MakeParcel(GeometryTestData.Rectangle(650_000, 6_860_000, 30, 40), "A-1", 1200, "UA");
        var b = MakeParcel(GeometryTestData.Rectangle(650_030, 6_860_000, 30, 40), "B-1", 1200, "UA");
        var service = BuildService(new[] { a, b });

        var result = await service.CreateAsync(
            new CreateLandUnitRequest("Assiette test", new[] { a.Id, b.Id }), CancellationToken.None);

        Assert.Equal(2, result.ParcelCount);
        Assert.Equal(2400m, result.TotalAreaSquareMeters);
        Assert.Equal("Draft", result.Status);
        Assert.Equal(4326, result.Geometry.SRID); // returned to frontend in WGS84
    }

    [Fact]
    public async Task CreateAsync_SingleParcel_IsAllowed()
    {
        var a = MakeParcel(GeometryTestData.Rectangle(650_000, 6_860_000, 30, 40), "A-1", 1200, "UA");
        var service = BuildService(new[] { a });

        var result = await service.CreateAsync(
            new CreateLandUnitRequest("Mono", new[] { a.Id }), CancellationToken.None);

        Assert.Equal(1, result.ParcelCount);
        Assert.Equal(1200m, result.TotalAreaSquareMeters);
    }

    [Fact]
    public async Task CreateAsync_NonContiguousParcels_Throws422WithBreakingParcels()
    {
        var a = MakeParcel(GeometryTestData.Rectangle(650_000, 6_860_000, 30, 40), "A-1", 1200, "UA");
        var b = MakeParcel(GeometryTestData.Rectangle(650_030, 6_860_000, 30, 40), "B-1", 1200, "UA");
        var far = MakeParcel(GeometryTestData.Rectangle(660_000, 6_860_000, 30, 40), "F-1", 1200, "UB");
        var service = BuildService(new[] { a, b, far });

        var ex = await Assert.ThrowsAsync<NotContiguousException>(() =>
            service.CreateAsync(new CreateLandUnitRequest("KO", new[] { a.Id, b.Id, far.Id }), CancellationToken.None));

        Assert.Contains(far.Id, ex.BreakingParcelIds);
    }

    [Fact]
    public async Task CreateAsync_UnknownParcel_ThrowsNotFound()
    {
        var a = MakeParcel(GeometryTestData.Rectangle(650_000, 6_860_000, 30, 40), "A-1", 1200, "UA");
        var service = BuildService(new[] { a });

        await Assert.ThrowsAsync<NotFoundException>(() =>
            service.CreateAsync(new CreateLandUnitRequest("KO", new[] { a.Id, Guid.NewGuid() }), CancellationToken.None));
    }

    [Fact]
    public async Task CreateAsync_EmptyName_ThrowsValidation()
    {
        var a = MakeParcel(GeometryTestData.Rectangle(650_000, 6_860_000, 30, 40), "A-1", 1200, "UA");
        var service = BuildService(new[] { a });

        await Assert.ThrowsAsync<InputValidationException>(() =>
            service.CreateAsync(new CreateLandUnitRequest("", new[] { a.Id }), CancellationToken.None));
    }
}
