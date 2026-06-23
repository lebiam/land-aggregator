using LandAggregator.Domain.Common;
using NetTopologySuite.Geometries;

namespace LandAggregator.Domain.Parcels;

/// <summary>Atomic cadastral parcel. Stored geometry is a MultiPolygon in EPSG:2154.</summary>
public class Parcel
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string CadastralReference { get; set; } = string.Empty;
    public string CityCode { get; set; } = string.Empty;
    public string CityName { get; set; } = string.Empty;
    public string Section { get; set; } = string.Empty;
    public string Number { get; set; } = string.Empty;
    public string? Address { get; set; }
    public decimal AreaSquareMeters { get; set; }
    public MultiPolygon Geometry { get; set; } = default!;
    public string? ZoneCode { get; set; }
    public decimal? CurrentBuildingFootprintSquareMeters { get; set; }
    public Guid DataSetVersionId { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    /// <summary>Effective zone code, falling back to UNKNOWN when none is set.</summary>
    public string EffectiveZoneCode =>
        string.IsNullOrWhiteSpace(ZoneCode) ? Zoning.ZoningProfile.UnknownZoneCode : ZoneCode;

    /// <summary>Validates the invariants of a parcel. Throws <see cref="DomainException"/> on violation.</summary>
    public void EnsureValid()
    {
        if (string.IsNullOrWhiteSpace(CadastralReference))
            throw new DomainException("La référence cadastrale est obligatoire.");
        if (AreaSquareMeters <= 0)
            throw new DomainException("La surface de la parcelle doit être strictement positive.");
        if (Geometry is null)
            throw new DomainException("La géométrie de la parcelle est obligatoire.");
        if (Geometry.IsEmpty)
            throw new DomainException("La géométrie de la parcelle ne peut pas être vide.");
        if (Geometry.SRID != Crs.Lambert93)
            throw new DomainException($"La géométrie doit être en EPSG:{Crs.Lambert93} (Lambert-93).");
        if (!Geometry.IsValid)
            throw new DomainException("La géométrie de la parcelle est invalide.");
    }
}
