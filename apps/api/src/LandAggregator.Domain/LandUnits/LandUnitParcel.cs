namespace LandAggregator.Domain.LandUnits;

/// <summary>Association between a LandUnit and a Parcel (a parcel may belong to several candidates).</summary>
public class LandUnitParcel
{
    public Guid LandUnitId { get; set; }
    public Guid ParcelId { get; set; }
    public DateTimeOffset AddedAt { get; set; } = DateTimeOffset.UtcNow;
}
