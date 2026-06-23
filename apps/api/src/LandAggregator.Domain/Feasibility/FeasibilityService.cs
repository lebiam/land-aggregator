using LandAggregator.Domain.Analysis;
using LandAggregator.Domain.Common;

namespace LandAggregator.Domain.Feasibility;

/// <summary>
/// Deterministic, illustrative V0 feasibility computation. Pure logic, no I/O.
/// Floor area = Σ(parcel area × zoning coefficient); housing = floor(floor area / 65);
/// parking = ceil(housing × 1.2); risk derived from the global opportunity score.
/// </summary>
public sealed class FeasibilityService
{
    public const decimal AverageHousingFloorAreaSquareMeters = 65m;
    public const decimal ParkingRatioPerHousing = 1.2m;

    public FeasibilityComputation Compute(LandUnitAnalysis analysis, decimal globalScore)
    {
        ArgumentNullException.ThrowIfNull(analysis);
        if (analysis.Parcels.Count == 0)
            throw new DomainException("Le calcul de faisabilité requiert au moins une parcelle.");

        var floorArea = analysis.EstimatedFloorAreaSquareMeters;
        var housing = (int)Math.Floor(floorArea / AverageHousingFloorAreaSquareMeters);
        var parking = (int)Math.Ceiling(housing * ParkingRatioPerHousing);
        var risk = ResolveRiskLevel(globalScore);

        var coefficients = analysis.Parcels
            .GroupBy(p => p.ZoneCode)
            .ToDictionary(g => g.Key, g => g.First().ZoneFloorAreaCoefficient);

        var assumptions = new FeasibilityAssumptions(
            CalculationVersion: CalculationVersions.Feasibility,
            ZoningCoefficients: coefficients,
            AverageHousingFloorAreaSquareMeters: AverageHousingFloorAreaSquareMeters,
            ParkingRatioPerHousing: ParkingRatioPerHousing,
            ComputedAt: DateTimeOffset.UtcNow,
            Disclaimer: Disclaimers.Feasibility);

        var warnings = new List<string> { Disclaimers.Feasibility };

        return new FeasibilityComputation(
            EstimatedBuildableFloorAreaSquareMeters: Math.Round(floorArea, 1, MidpointRounding.AwayFromZero),
            EstimatedHousingCount: housing,
            EstimatedParkingCount: parking,
            RiskLevel: risk,
            Assumptions: assumptions,
            CalculationVersion: CalculationVersions.Feasibility,
            Warnings: warnings);
    }

    public static RiskLevel ResolveRiskLevel(decimal globalScore) => globalScore switch
    {
        >= 75m => RiskLevel.Low,
        >= 55m => RiskLevel.Medium,
        _ => RiskLevel.High
    };
}

public sealed record FeasibilityAssumptions(
    string CalculationVersion,
    IReadOnlyDictionary<string, decimal> ZoningCoefficients,
    decimal AverageHousingFloorAreaSquareMeters,
    decimal ParkingRatioPerHousing,
    DateTimeOffset ComputedAt,
    string Disclaimer);

public sealed record FeasibilityComputation(
    decimal EstimatedBuildableFloorAreaSquareMeters,
    int EstimatedHousingCount,
    int EstimatedParkingCount,
    RiskLevel RiskLevel,
    FeasibilityAssumptions Assumptions,
    string CalculationVersion,
    IReadOnlyList<string> Warnings);
