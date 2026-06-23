using NetTopologySuite.Geometries;

namespace LandAggregator.Application.Parcels;

public sealed record DataProvenanceDto(
    Guid DataSetVersionId,
    string SourceName,
    string SourceVersion,
    DateTimeOffset ImportedAt,
    string Status);

public sealed record NeighborDto(
    Guid ParcelId,
    string CadastralReference,
    string RelationType,
    decimal? SharedBoundaryMeters);

/// <summary>Detailed parcel card. <see cref="Geometry"/> is in EPSG:4326 (GeoJSON).</summary>
public sealed record ParcelDetailDto(
    Guid Id,
    string CadastralReference,
    string CityCode,
    string CityName,
    string Section,
    string Number,
    string? Address,
    decimal AreaSquareMeters,
    string ZoneCode,
    decimal? CurrentBuildingFootprintSquareMeters,
    NetTopologySuite.Geometries.Geometry Geometry,
    DataProvenanceDto? Provenance,
    IReadOnlyList<NeighborDto> Neighbors);
