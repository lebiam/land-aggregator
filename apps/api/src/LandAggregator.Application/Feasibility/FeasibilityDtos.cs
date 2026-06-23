using LandAggregator.Domain.Feasibility;

namespace LandAggregator.Application.Feasibility;

public sealed record FeasibilityScenarioDto(
    Guid Id,
    Guid LandUnitId,
    decimal EstimatedBuildableFloorAreaSquareMeters,
    int EstimatedHousingCount,
    int EstimatedParkingCount,
    string RiskLevel,
    string AssumptionsJson,
    string CalculationVersion,
    IReadOnlyList<string> Warnings,
    DateTimeOffset CreatedAt);

public static class FeasibilityMapper
{
    public static FeasibilityScenarioDto ToDto(FeasibilityScenario e) => new(
        e.Id,
        e.LandUnitId,
        e.EstimatedBuildableFloorAreaSquareMeters,
        e.EstimatedHousingCount,
        e.EstimatedParkingCount,
        e.RiskLevel.ToString(),
        e.AssumptionsJson,
        e.CalculationVersion,
        new[] { LandAggregator.Domain.Common.Disclaimers.Feasibility },
        e.CreatedAt);
}
