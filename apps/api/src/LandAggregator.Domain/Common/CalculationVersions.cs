namespace LandAggregator.Domain.Common;

/// <summary>
/// Versions of the deterministic calculation rules. Persisted alongside every
/// result so that any score / scenario / note can be reproduced and audited.
/// </summary>
public static class CalculationVersions
{
    public const string Score = "score-v0.1.0";
    public const string Feasibility = "feasibility-v0.1.0";
    public const string NarrativeGenerator = "deterministic-narrative-v0.1.0";
}
