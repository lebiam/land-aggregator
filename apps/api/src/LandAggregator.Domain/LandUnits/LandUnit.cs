using NetTopologySuite.Geometries;

namespace LandAggregator.Domain.LandUnits;

public enum LandUnitStatus
{
    Draft,
    ToAnalyze,
    Interesting,
    ToContact,
    Rejected,
    Converted
}

/// <summary>
/// A candidate land assembly (assiette foncière) — the central business concept (ADR-001).
/// Contains 1..n parcels; its geometry is the spatial union of its parcels (EPSG:2154).
/// </summary>
public class LandUnit
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public LandUnitStatus Status { get; set; } = LandUnitStatus.Draft;
    public MultiPolygon Geometry { get; set; } = default!;
    public decimal TotalAreaSquareMeters { get; set; }
    public int ParcelCount { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
    public string CreatedBy { get; set; } = "local-dev";

    public List<LandUnitParcel> Parcels { get; set; } = new();
}
