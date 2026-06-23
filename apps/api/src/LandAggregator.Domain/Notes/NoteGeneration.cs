using LandAggregator.Domain.Feasibility;
using LandAggregator.Domain.Scoring;

namespace LandAggregator.Domain.Notes;

/// <summary>Provenance of the data underpinning a note.</summary>
public sealed record NoteDataProvenance(string SourceName, string SourceVersion, DateTimeOffset ImportedAt);

/// <summary>
/// Everything the narrative generator needs. Assembled by the application layer from the
/// LandUnit, its latest score and feasibility scenario, the zoning and the data provenance.
/// </summary>
public sealed record NoteGenerationContext(
    Guid LandUnitId,
    string LandUnitName,
    string Localisation,
    IReadOnlyList<string> CadastralReferences,
    decimal TotalAreaSquareMeters,
    string DominantZoneCode,
    ScoreComputation Score,
    FeasibilityComputation Feasibility,
    NoteDataProvenance Provenance);

/// <summary>Structured note content produced by an <see cref="IOpportunityNarrativeGenerator"/>.</summary>
public sealed record NoteContent(
    string Title,
    string Summary,
    IReadOnlyList<string> Strengths,
    IReadOnlyList<string> Weaknesses,
    IReadOnlyList<string> Risks,
    IReadOnlyList<string> Assumptions,
    NoteDataProvenance Provenance,
    string Recommendation,
    string GeneratorVersion);

/// <summary>
/// Extension point separating deterministic calculation from narrative synthesis.
/// V0 ships a deterministic implementation; a future LLM-backed implementation can be
/// bound by DI without touching the domain. No LLM, no provider key in V0.
/// </summary>
public interface IOpportunityNarrativeGenerator
{
    NoteContent Generate(NoteGenerationContext context);
}
