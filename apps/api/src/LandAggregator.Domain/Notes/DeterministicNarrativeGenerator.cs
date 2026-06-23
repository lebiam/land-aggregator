using System.Globalization;
using LandAggregator.Domain.Common;
using LandAggregator.Domain.Feasibility;

namespace LandAggregator.Domain.Notes;

/// <summary>
/// Deterministic V0 narrative generator: same inputs always yield the same note.
/// No LLM. The recommendation follows fixed score thresholds (prompt §15).
/// </summary>
public sealed class DeterministicNarrativeGenerator : IOpportunityNarrativeGenerator
{
    private static readonly NumberFormatInfo Fr = FrenchFormatting.Numbers;

    public NoteContent Generate(NoteGenerationContext c)
    {
        ArgumentNullException.ThrowIfNull(c);

        var score = c.Score;
        var area = c.TotalAreaSquareMeters.ToString("N0", Fr);
        var floor = c.Feasibility.EstimatedBuildableFloorAreaSquareMeters.ToString("N0", Fr);

        var title = $"Note d'opportunité — {c.LandUnitName}";

        var summary =
            $"Assiette foncière « {c.LandUnitName} » située à {c.Localisation}, composée de " +
            $"{c.CadastralReferences.Count} parcelle(s) pour une surface totale d'environ {area} m². " +
            $"Zonage dominant {c.DominantZoneCode}. Score global {score.GlobalScore.ToString(Fr)}/100. " +
            $"Potentiel constructible indicatif d'environ {floor} m² " +
            $"({c.Feasibility.EstimatedHousingCount} logement(s) indicatif(s)).";

        var strengths = new List<string>();
        var weaknesses = new List<string>();

        if (score.UrbanPlanningScore >= 75)
            strengths.Add($"Zonage favorable (urbanisme {score.UrbanPlanningScore.ToString(Fr)}/100).");
        else
            weaknesses.Add($"Zonage peu favorable (urbanisme {score.UrbanPlanningScore.ToString(Fr)}/100).");

        if (score.GeometryScore >= 60)
            strengths.Add($"Surface exploitable (géométrie {score.GeometryScore.ToString(Fr)}/100, ~{area} m²).");
        else
            weaknesses.Add($"Surface limitée (géométrie {score.GeometryScore.ToString(Fr)}/100, ~{area} m²).");

        if (score.ParcelCount == 1)
            strengths.Add("Assiette mono-parcellaire : complexité parcellaire faible.");
        else
            weaknesses.Add($"Assemblage de {score.ParcelCount} parcelles : complexité parcellaire à gérer.");

        if (score.FinancialPotentialScore >= 60)
            strengths.Add($"Potentiel économique indicatif intéressant (~{floor} m² de surface plancher).");
        else
            weaknesses.Add($"Potentiel économique indicatif modéré (~{floor} m² de surface plancher).");

        if (score.DistinctZoneCount > 1)
            weaknesses.Add($"{score.DistinctZoneCount} zonages distincts : hétérogénéité réglementaire.");

        var risks = new List<string>
        {
            $"Niveau de risque indicatif du scénario : {RiskLabel(c.Feasibility.RiskLevel)}.",
            "Risques réglementaires, naturels et techniques NON intégrés en V0 (score neutre 60/100).",
            "Données de localisation avancées NON intégrées en V0 (score neutre 60/100).",
            "Aucune donnée propriétaire ni de marché (DVF) intégrée en V0."
        };

        var assumptions = new List<string>
        {
            $"Version de calcul du score : {score.CalculationVersion}.",
            $"Version de calcul de la faisabilité : {c.Feasibility.CalculationVersion}.",
            $"Surface plancher = Σ (surface parcelle × coefficient de zonage).",
            $"Surface moyenne par logement : {FeasibilityService.AverageHousingFloorAreaSquareMeters.ToString(Fr)} m².",
            $"Ratio de stationnement : {FeasibilityService.ParkingRatioPerHousing.ToString(Fr)} place(s) par logement.",
            Disclaimers.Zoning
        };

        var recommendation = ResolveRecommendation(score.GlobalScore);

        return new NoteContent(
            Title: title,
            Summary: summary,
            Strengths: strengths,
            Weaknesses: weaknesses,
            Risks: risks,
            Assumptions: assumptions,
            Provenance: c.Provenance,
            Recommendation: recommendation,
            GeneratorVersion: CalculationVersions.NarrativeGenerator);
    }

    public static string ResolveRecommendation(decimal globalScore) => globalScore switch
    {
        >= 75m => "À approfondir",
        >= 55m => "À qualifier",
        _ => "À écarter ou à investiguer avec prudence"
    };

    private static string RiskLabel(RiskLevel level) => level switch
    {
        RiskLevel.Low => "Faible",
        RiskLevel.Medium => "Modéré",
        RiskLevel.High => "Élevé",
        _ => level.ToString()
    };
}
