using System.Text.Json;
using LandAggregator.Domain.Common;
using LandAggregator.Domain.Notes;

namespace LandAggregator.Application.Notes;

public sealed record OpportunityNoteDto(
    Guid Id,
    Guid LandUnitId,
    string Title,
    string Summary,
    IReadOnlyList<string> Strengths,
    IReadOnlyList<string> Weaknesses,
    IReadOnlyList<string> Risks,
    IReadOnlyList<string> Assumptions,
    NoteDataProvenance? Provenance,
    string Recommendation,
    string Disclaimer,
    DateTimeOffset GeneratedAt,
    string GeneratorVersion);

public static class NoteMapper
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public static OpportunityNote ToEntity(Guid landUnitId, NoteContent content) => new()
    {
        LandUnitId = landUnitId,
        Title = content.Title,
        Summary = content.Summary,
        StrengthsJson = JsonSerializer.Serialize(content.Strengths, JsonOptions),
        WeaknessesJson = JsonSerializer.Serialize(content.Weaknesses, JsonOptions),
        RisksJson = JsonSerializer.Serialize(content.Risks, JsonOptions),
        AssumptionsJson = JsonSerializer.Serialize(content.Assumptions, JsonOptions),
        DataProvenanceJson = JsonSerializer.Serialize(content.Provenance, JsonOptions),
        Recommendation = content.Recommendation,
        GeneratorVersion = content.GeneratorVersion,
        GeneratedAt = DateTimeOffset.UtcNow
    };

    public static OpportunityNoteDto ToDto(OpportunityNote e) => new(
        e.Id,
        e.LandUnitId,
        e.Title,
        e.Summary,
        Deserialize(e.StrengthsJson),
        Deserialize(e.WeaknessesJson),
        Deserialize(e.RisksJson),
        Deserialize(e.AssumptionsJson),
        DeserializeProvenance(e.DataProvenanceJson),
        e.Recommendation,
        Disclaimers.General,
        e.GeneratedAt,
        e.GeneratorVersion);

    private static IReadOnlyList<string> Deserialize(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return Array.Empty<string>();
        return JsonSerializer.Deserialize<List<string>>(json, JsonOptions) ?? new List<string>();
    }

    private static NoteDataProvenance? DeserializeProvenance(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return null;
        return JsonSerializer.Deserialize<NoteDataProvenance>(json, JsonOptions);
    }
}
