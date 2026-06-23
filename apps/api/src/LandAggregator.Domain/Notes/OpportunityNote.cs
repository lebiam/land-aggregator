namespace LandAggregator.Domain.Notes;

/// <summary>A structured, persisted, printable opportunity note for a LandUnit.</summary>
public class OpportunityNote
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid LandUnitId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string StrengthsJson { get; set; } = "[]";
    public string WeaknessesJson { get; set; } = "[]";
    public string RisksJson { get; set; } = "[]";
    public string AssumptionsJson { get; set; } = "[]";
    public string DataProvenanceJson { get; set; } = "{}";
    public string Recommendation { get; set; } = string.Empty;
    public DateTimeOffset GeneratedAt { get; set; } = DateTimeOffset.UtcNow;
    public string GeneratorVersion { get; set; } = string.Empty;
}
