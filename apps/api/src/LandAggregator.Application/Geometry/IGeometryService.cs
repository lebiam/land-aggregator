using NetTopologySuite.Geometries;

namespace LandAggregator.Application.Geometry;

/// <summary>Result of a contiguity check over a set of parcels.</summary>
public sealed record ContiguityResult(bool IsContiguous, IReadOnlyList<Guid> BreakingParcelIds);

/// <summary>One parcel geometry tagged with its id, used for spatial operations.</summary>
public sealed record IdentifiedGeometry(Guid Id, NetTopologySuite.Geometries.Geometry Geometry);

/// <summary>
/// Backend-side geometric operations (EPSG:2154 metric). The union, area and contiguity are
/// the source of truth when building a LandUnit; the frontend never supplies geometry.
/// Implemented with NetTopologySuite (+ ProjNet for CRS transforms) so it is unit-testable
/// without a database. The same operations can be delegated to PostGIS server-side.
/// </summary>
public interface IGeometryService
{
    /// <summary>Reprojects a WGS84 (4326) geometry to Lambert-93 (2154).</summary>
    MultiPolygon ToLambert93(NetTopologySuite.Geometries.Geometry wgs84);

    /// <summary>Reprojects a Lambert-93 (2154) geometry to WGS84 (4326) for the frontend.</summary>
    NetTopologySuite.Geometries.Geometry ToWgs84(NetTopologySuite.Geometries.Geometry lambert93);

    /// <summary>Area in square meters of a Lambert-93 geometry.</summary>
    decimal AreaSquareMeters(NetTopologySuite.Geometries.Geometry lambert93);

    /// <summary>Spatial union of Lambert-93 geometries, returned as a MultiPolygon.</summary>
    MultiPolygon Union(IReadOnlyCollection<NetTopologySuite.Geometries.Geometry> lambert93Geometries);

    /// <summary>
    /// Checks whether the parcels form a single connected assembly. Returns the parcels that
    /// break continuity (those disconnected from the main component) when not contiguous.
    /// </summary>
    ContiguityResult CheckContiguity(IReadOnlyList<IdentifiedGeometry> parcels);
}
