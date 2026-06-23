namespace LandAggregator.Domain.Analysis;

/// <summary>
/// Per-parcel inputs used by the deterministic scoring and feasibility services.
/// All values are derived server-side from persisted data (never from the client).
/// </summary>
public sealed record ParcelAnalysisInput(
    Guid ParcelId,
    string CadastralReference,
    decimal AreaSquareMeters,
    string ZoneCode,
    int ZoneUrbanPlanningScore,
    decimal ZoneFloorAreaCoefficient);

/// <summary>
/// The full analysis context for one LandUnit: the union total area (computed from geometry
/// by the backend) plus the list of member parcels.
/// </summary>
public sealed record LandUnitAnalysis(
    decimal TotalAreaSquareMeters,
    IReadOnlyList<ParcelAnalysisInput> Parcels)
{
    public int ParcelCount => Parcels.Count;

    public int DistinctZoneCount => Parcels.Select(p => p.ZoneCode).Distinct().Count();

    /// <summary>Estimated buildable floor area = Σ (parcel area × zoning coefficient).</summary>
    public decimal EstimatedFloorAreaSquareMeters =>
        Parcels.Sum(p => p.AreaSquareMeters * p.ZoneFloorAreaCoefficient);

    public string DominantZoneCode =>
        Parcels
            .GroupBy(p => p.ZoneCode)
            .OrderByDescending(g => g.Sum(p => p.AreaSquareMeters))
            .Select(g => g.Key)
            .FirstOrDefault() ?? Zoning.ZoningProfile.UnknownZoneCode;
}
