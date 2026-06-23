using LandAggregator.Application.Geometry;
using LandAggregator.Domain.Common;
using NetTopologySuite.Geometries;
using Xunit;

namespace LandAggregator.Application.Tests;

public class NtsGeometryServiceTests
{
    private readonly NtsGeometryService _sut = new();

    [Fact]
    public void AreaSquareMeters_Rectangle_IsWidthTimesHeight()
    {
        var rect = GeometryTestData.Rectangle(650_000, 6_860_000, 30, 40);
        Assert.Equal(1200m, _sut.AreaSquareMeters(rect));
    }

    [Fact]
    public void Union_TwoAdjacentRectangles_ProducesSingleAreaSum()
    {
        var a = GeometryTestData.Rectangle(650_000, 6_860_000, 30, 40); // 1200
        var b = GeometryTestData.Rectangle(650_030, 6_860_000, 30, 40); // 1200, shares edge x=650030

        var union = _sut.Union(new NetTopologySuite.Geometries.Geometry[] { a, b });

        Assert.Equal(2400m, _sut.AreaSquareMeters(union));
        Assert.Equal(1, union.NumGeometries); // single connected polygon
    }

    [Fact]
    public void CheckContiguity_AdjacentParcels_AreContiguous()
    {
        var a = new IdentifiedGeometry(Guid.NewGuid(), GeometryTestData.Rectangle(650_000, 6_860_000, 30, 40));
        var b = new IdentifiedGeometry(Guid.NewGuid(), GeometryTestData.Rectangle(650_030, 6_860_000, 30, 40));

        var result = _sut.CheckContiguity(new[] { a, b });

        Assert.True(result.IsContiguous);
        Assert.Empty(result.BreakingParcelIds);
    }

    [Fact]
    public void CheckContiguity_DisjointParcel_IsReportedAsBreaking()
    {
        var a = new IdentifiedGeometry(Guid.NewGuid(), GeometryTestData.Rectangle(650_000, 6_860_000, 30, 40));
        var b = new IdentifiedGeometry(Guid.NewGuid(), GeometryTestData.Rectangle(650_030, 6_860_000, 30, 40));
        var far = new IdentifiedGeometry(Guid.NewGuid(), GeometryTestData.Rectangle(660_000, 6_860_000, 30, 40));

        var result = _sut.CheckContiguity(new[] { a, b, far });

        Assert.False(result.IsContiguous);
        Assert.Contains(far.Id, result.BreakingParcelIds);
    }

    [Fact]
    public void CheckContiguity_SingleParcel_IsContiguous()
    {
        var a = new IdentifiedGeometry(Guid.NewGuid(), GeometryTestData.Rectangle(650_000, 6_860_000, 30, 40));
        Assert.True(_sut.CheckContiguity(new[] { a }).IsContiguous);
    }

    [Fact]
    public void Transform_RoundTrip_2154_To_4326_AndBack_PreservesCoordinates()
    {
        var rect = GeometryTestData.Rectangle(650_000, 6_860_000, 30, 40);

        var wgs84 = _sut.ToWgs84(rect);
        Assert.Equal(Crs.Wgs84, wgs84.SRID);
        // Coordinates should look like lon/lat in France (~ a few degrees E, ~46-49 N).
        Assert.InRange(wgs84.Coordinates[0].X, -5d, 10d);
        Assert.InRange(wgs84.Coordinates[0].Y, 41d, 52d);

        var back = _sut.ToLambert93(wgs84);
        Assert.Equal(Crs.Lambert93, back.SRID);
        Assert.Equal(1200m, _sut.AreaSquareMeters(back)); // area preserved within rounding
    }
}
