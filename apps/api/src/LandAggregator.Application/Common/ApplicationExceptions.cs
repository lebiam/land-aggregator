namespace LandAggregator.Application.Common;

/// <summary>Thrown when a requested resource does not exist (maps to HTTP 404).</summary>
public sealed class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message) { }
}

/// <summary>Thrown when input fails validation (maps to HTTP 400).</summary>
public sealed class InputValidationException : Exception
{
    public IReadOnlyDictionary<string, string[]> Errors { get; }

    public InputValidationException(IReadOnlyDictionary<string, string[]> errors)
        : base("La requête est invalide.")
        => Errors = errors;
}

/// <summary>
/// Thrown when a selection of parcels is not spatially contiguous (maps to HTTP 422).
/// Carries the parcels that break continuity.
/// </summary>
public sealed class NotContiguousException : Exception
{
    public IReadOnlyList<Guid> BreakingParcelIds { get; }

    public NotContiguousException(IReadOnlyList<Guid> breakingParcelIds)
        : base("La sélection de parcelles n'est pas contiguë : elle ne forme pas une assiette continue.")
        => BreakingParcelIds = breakingParcelIds;
}
