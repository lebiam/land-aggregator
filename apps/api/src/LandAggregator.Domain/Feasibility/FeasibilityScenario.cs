namespace LandAggregator.Domain.Feasibility;

public enum RiskLevel
{
    Low,
    Medium,
    High
}

/// <summary>A simplified, historised feasibility scenario for a LandUnit (illustrative only).</summary>
public class FeasibilityScenario
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid LandUnitId { get; set; }
    public decimal EstimatedBuildableFloorAreaSquareMeters { get; set; }
    public int EstimatedHousingCount { get; set; }
    public int EstimatedParkingCount { get; set; }
    public RiskLevel RiskLevel { get; set; }
    public string AssumptionsJson { get; set; } = "{}";
    public string CalculationVersion { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
