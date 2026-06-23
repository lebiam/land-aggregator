using LandAggregator.Domain.Common;
using NetTopologySuite;
using NetTopologySuite.Geometries;

namespace LandAggregator.Application.Tests;

internal static class GeometryTestData
{
    private static readonly GeometryFactory Factory2154 =
        NtsGeometryServices.Instance.CreateGeometryFactory(Crs.Lambert93);

    /// <summary>Axis-aligned rectangle in Lambert-93 (meters). Area = width × height m².</summary>
    public static MultiPolygon Rectangle(double originX, double originY, double width, double height)
    {
        var shell = Factory2154.CreateLinearRing(new[]
        {
            new Coordinate(originX, originY),
            new Coordinate(originX + width, originY),
            new Coordinate(originX + width, originY + height),
            new Coordinate(originX, originY + height),
            new Coordinate(originX, originY)
        });
        var polygon = Factory2154.CreatePolygon(shell);
        return Factory2154.CreateMultiPolygon(new[] { polygon });
    }
}
