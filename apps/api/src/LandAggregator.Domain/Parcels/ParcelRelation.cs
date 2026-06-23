using LandAggregator.Domain.Common;

namespace LandAggregator.Domain.Parcels;

public enum ParcelRelationType
{
    Adjacent,
    Near,
    Overlap,
    SameZoningArea
}

/// <summary>
/// An edge of the parcel graph (stored in SQL, not a graph DB — see ADR-004).
/// Adjacency is symmetric and stored once with <c>SourceParcelId &lt; TargetParcelId</c>.
/// </summary>
public class ParcelRelation
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid SourceParcelId { get; set; }
    public Guid TargetParcelId { get; set; }
    public ParcelRelationType RelationType { get; set; }
    public decimal? SharedBoundaryMeters { get; set; }
    public decimal? DistanceMeters { get; set; }
    public DateTimeOffset ComputedAt { get; set; } = DateTimeOffset.UtcNow;
    public Guid DataSetVersionId { get; set; }

    /// <summary>
    /// Creates a relation enforcing canonical ordering (no self-relation, no logical duplicate).
    /// </summary>
    public static ParcelRelation Create(
        Guid a,
        Guid b,
        ParcelRelationType type,
        Guid dataSetVersionId,
        decimal? sharedBoundaryMeters = null,
        decimal? distanceMeters = null)
    {
        if (a == b)
            throw new DomainException("Une relation ne peut pas relier une parcelle à elle-même.");

        var (source, target) = a.CompareTo(b) < 0 ? (a, b) : (b, a);
        return new ParcelRelation
        {
            SourceParcelId = source,
            TargetParcelId = target,
            RelationType = type,
            SharedBoundaryMeters = sharedBoundaryMeters,
            DistanceMeters = distanceMeters,
            DataSetVersionId = dataSetVersionId,
            ComputedAt = DateTimeOffset.UtcNow
        };
    }
}
