using System.Globalization;
using LandAggregator.Domain.Analysis;
using LandAggregator.Domain.Common;

namespace LandAggregator.Domain.Scoring;

/// <summary>
/// Deterministic, explainable opportunity scoring (V0). Pure logic, no I/O — fully unit-testable.
/// Component weights (GlobalScore): UrbanPlanning 30%, Geometry 20%, ParcelAssembly 15%,
/// FinancialPotential 15%, Location 10%, Risk 10%. See docs/user-stories/US-006 and prompt §13.
/// </summary>
public sealed class OpportunityScoringService
{
    public const decimal NeutralLocationScore = 60m;
    public const decimal NeutralRiskScore = 60m;

    private const decimal MultiZonePenalty = 10m;

    public ScoreComputation Compute(LandUnitAnalysis analysis)
    {
        ArgumentNullException.ThrowIfNull(analysis);
        if (analysis.Parcels.Count == 0)
            throw new DomainException("Le calcul de score requiert au moins une parcelle.");

        var urban = ComputeUrbanPlanningScore(analysis);
        var geometry = ComputeGeometryScore(analysis.TotalAreaSquareMeters);
        var assembly = ComputeParcelAssemblyScore(analysis.ParcelCount);
        var financial = ComputeFinancialPotentialScore(analysis.EstimatedFloorAreaSquareMeters);
        var location = NeutralLocationScore;
        var risk = NeutralRiskScore;

        var global = Round1(
            urban * 0.30m +
            geometry * 0.20m +
            assembly * 0.15m +
            financial * 0.15m +
            location * 0.10m +
            risk * 0.10m);

        var warnings = new List<string>
        {
            "Score de localisation provisoire : données de localisation avancées non intégrées en V0.",
            "Score de risque provisoire : risques réglementaires, naturels et techniques non intégrés en V0.",
            Disclaimers.General
        };

        var explanation = BuildExplanation(analysis, urban, geometry, assembly, financial, global);

        return new ScoreComputation(
            GlobalScore: global,
            UrbanPlanningScore: urban,
            GeometryScore: geometry,
            LocationScore: location,
            ParcelAssemblyScore: assembly,
            FinancialPotentialScore: financial,
            RiskScore: risk,
            EstimatedFloorAreaSquareMeters: Round1(analysis.EstimatedFloorAreaSquareMeters),
            TotalAreaSquareMeters: analysis.TotalAreaSquareMeters,
            ParcelCount: analysis.ParcelCount,
            DistinctZoneCount: analysis.DistinctZoneCount,
            Explanation: explanation,
            CalculationVersion: CalculationVersions.Score,
            Warnings: warnings);
    }

    public decimal ComputeUrbanPlanningScore(LandUnitAnalysis analysis)
    {
        var totalArea = analysis.Parcels.Sum(p => p.AreaSquareMeters);
        if (totalArea <= 0)
            return 0m;

        var weighted = analysis.Parcels.Sum(p => p.ZoneUrbanPlanningScore * p.AreaSquareMeters) / totalArea;

        if (analysis.DistinctZoneCount > 1)
            weighted -= MultiZonePenalty;

        return Clamp(Round1(weighted));
    }

    public decimal ComputeGeometryScore(decimal totalAreaSquareMeters) => totalAreaSquareMeters switch
    {
        >= 1500m => 90m,
        >= 1000m => 75m,
        >= 600m => 60m,
        _ => 35m
    };

    public decimal ComputeParcelAssemblyScore(int parcelCount) => parcelCount switch
    {
        <= 1 => 90m,
        2 => 75m,
        3 => 60m,
        _ => 40m
    };

    public decimal ComputeFinancialPotentialScore(decimal estimatedFloorAreaSquareMeters) =>
        estimatedFloorAreaSquareMeters switch
        {
            >= 1500m => 90m,
            >= 1000m => 75m,
            >= 500m => 60m,
            _ => 35m
        };

    private static string BuildExplanation(
        LandUnitAnalysis analysis,
        decimal urban,
        decimal geometry,
        decimal assembly,
        decimal financial,
        decimal global)
    {
        var ci = FrenchFormatting.Numbers;
        var area = analysis.TotalAreaSquareMeters.ToString("N0", ci);
        var floor = analysis.EstimatedFloorAreaSquareMeters.ToString("N0", ci);

        var positives = new List<string>();
        var limits = new List<string>();

        positives.Add($"zonage dominant {analysis.DominantZoneCode} (score urbanisme {urban.ToString(ci)}/100)");
        positives.Add($"surface totale d'environ {area} m² (score géométrie {geometry.ToString(ci)}/100)");

        if (analysis.ParcelCount == 1)
            positives.Add("assiette mono-parcellaire, complexité parcellaire faible");
        else
            limits.Add($"assemblage de {analysis.ParcelCount} parcelles, complexité parcellaire à surveiller");

        if (analysis.DistinctZoneCount > 1)
            limits.Add($"présence de {analysis.DistinctZoneCount} zonages distincts (pénalité appliquée)");

        positives.Add($"surface plancher indicative d'environ {floor} m² (potentiel économique {financial.ToString(ci)}/100)");

        var sb = new System.Text.StringBuilder();
        sb.Append($"Score global {global.ToString(ci)}/100. ");
        sb.Append("Points positifs : ").Append(string.Join(" ; ", positives)).Append(". ");
        if (limits.Count > 0)
            sb.Append("Limites : ").Append(string.Join(" ; ", limits)).Append(". ");
        sb.Append("Données manquantes : la localisation fine et les risques (réglementaires, naturels, ");
        sb.Append("techniques) sont volontairement neutres (60/100) dans cette V0. ");
        sb.Append($"Version de calcul : {CalculationVersions.Score}. ");
        sb.Append(Disclaimers.General);
        return sb.ToString();
    }

    private static decimal Clamp(decimal value) => Math.Clamp(value, 0m, 100m);

    private static decimal Round1(decimal value) => Math.Round(value, 1, MidpointRounding.AwayFromZero);
}

public sealed record ScoreComputation(
    decimal GlobalScore,
    decimal UrbanPlanningScore,
    decimal GeometryScore,
    decimal LocationScore,
    decimal ParcelAssemblyScore,
    decimal FinancialPotentialScore,
    decimal RiskScore,
    decimal EstimatedFloorAreaSquareMeters,
    decimal TotalAreaSquareMeters,
    int ParcelCount,
    int DistinctZoneCount,
    string Explanation,
    string CalculationVersion,
    IReadOnlyList<string> Warnings);
