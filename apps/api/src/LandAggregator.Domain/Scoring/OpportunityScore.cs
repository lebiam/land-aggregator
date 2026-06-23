namespace LandAggregator.Domain.Scoring;

/// <summary>
/// A deterministic, explainable, historised opportunity score for a LandUnit.
/// No <c>AcquisitionScore</c> in V0 (no reliable ownership data).
/// </summary>
public class OpportunityScore
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid LandUnitId { get; set; }
    public decimal GlobalScore { get; set; }
    public decimal UrbanPlanningScore { get; set; }
    public decimal GeometryScore { get; set; }
    public decimal LocationScore { get; set; }

    /// <summary>Parcel assembly complexity ("Complexité parcellaire" in the UI).</summary>
    public decimal ParcelAssemblyScore { get; set; }
    public decimal FinancialPotentialScore { get; set; }
    public decimal RiskScore { get; set; }
    public string Explanation { get; set; } = string.Empty;
    public string CalculationVersion { get; set; } = string.Empty;
    public string InputsSnapshotJson { get; set; } = "{}";
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
