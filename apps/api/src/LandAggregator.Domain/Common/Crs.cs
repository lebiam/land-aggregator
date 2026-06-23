namespace LandAggregator.Domain.Common;

/// <summary>
/// Coordinate reference systems used by the product.
/// Internal storage and metric computations use Lambert-93 (EPSG:2154);
/// data exchanged with the frontend uses WGS84 (EPSG:4326).
/// See ADR-002.
/// </summary>
public static class Crs
{
    /// <summary>Lambert-93 — projected metric CRS for metropolitan France.</summary>
    public const int Lambert93 = 2154;

    /// <summary>WGS84 — geographic CRS expected by Leaflet/GeoJSON.</summary>
    public const int Wgs84 = 4326;
}
