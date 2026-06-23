using LandAggregator.Domain.Scoring;

namespace LandAggregator.Application.Scoring;

public sealed record ScoreDto(
    Guid Id,
    Guid LandUnitId,
    decimal GlobalScore,
    decimal UrbanPlanningScore,
    decimal GeometryScore,
    decimal LocationScore,
    decimal ParcelAssemblyScore,
    decimal FinancialPotentialScore,
    decimal RiskScore,
    string Explanation,
    string CalculationVersion,
    string InputsSnapshotJson,
    IReadOnlyList<string> Warnings,
    DateTimeOffset CreatedAt);

public static class ScoreMapper
{
    public static readonly IReadOnlyList<string> StandardWarnings = new[]
    {
        "Score de localisation provisoire : données de localisation avancées non intégrées en V0.",
        "Score de risque provisoire : risques réglementaires, naturels et techniques non intégrés en V0.",
        LandAggregator.Domain.Common.Disclaimers.General
    };

    public static ScoreDto ToDto(OpportunityScore e) => new(
        e.Id, e.LandUnitId, e.GlobalScore, e.UrbanPlanningScore, e.GeometryScore, e.LocationScore,
        e.ParcelAssemblyScore, e.FinancialPotentialScore, e.RiskScore, e.Explanation,
        e.CalculationVersion, e.InputsSnapshotJson, StandardWarnings, e.CreatedAt);
}
