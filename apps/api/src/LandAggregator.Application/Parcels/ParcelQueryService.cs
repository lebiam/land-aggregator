using LandAggregator.Application.Abstractions;
using LandAggregator.Application.Common;
using LandAggregator.Application.Geometry;
using LandAggregator.Domain.Parcels;
using NetTopologySuite.Features;

namespace LandAggregator.Application.Parcels;

/// <summary>Read-side service for parcels. Returns GeoJSON (EPSG:4326) and detail cards.</summary>
public sealed class ParcelQueryService
{
    private readonly IParcelRepository _parcels;
    private readonly IDataSetVersionRepository _dataSets;
    private readonly IGeometryService _geometry;

    public ParcelQueryService(
        IParcelRepository parcels, IDataSetVersionRepository dataSets, IGeometryService geometry)
    {
        _parcels = parcels;
        _dataSets = dataSets;
        _geometry = geometry;
    }

    /// <summary>Returns the matching parcels as a GeoJSON FeatureCollection in EPSG:4326.</summary>
    public async Task<FeatureCollection> GetFeatureCollectionAsync(ParcelFilter filter, CancellationToken ct)
    {
        var parcels = await _parcels.ListAsync(filter, ct);
        var collection = new FeatureCollection();

        NetTopologySuite.Geometries.Envelope? bbox = filter.HasBoundingBox
            ? new NetTopologySuite.Geometries.Envelope(
                filter.MinLon!.Value, filter.MaxLon!.Value, filter.MinLat!.Value, filter.MaxLat!.Value)
            : null;

        foreach (var parcel in parcels)
        {
            var geometry = _geometry.ToWgs84(parcel.Geometry);
            if (bbox is not null && !geometry.EnvelopeInternal.Intersects(bbox))
                continue;

            var attributes = new AttributesTable
            {
                { "id", parcel.Id },
                { "cadastralReference", parcel.CadastralReference },
                { "cityName", parcel.CityName },
                { "areaSquareMeters", parcel.AreaSquareMeters },
                { "zoneCode", parcel.EffectiveZoneCode },
                { "currentBuildingFootprintSquareMeters", parcel.CurrentBuildingFootprintSquareMeters }
            };
            collection.Add(new Feature(geometry, attributes));
        }

        return collection;
    }

    public async Task<ParcelDetailDto> GetDetailAsync(Guid id, CancellationToken ct)
    {
        var parcel = await _parcels.GetByIdAsync(id, ct)
            ?? throw new NotFoundException($"Parcelle introuvable : {id}.");

        var neighbors = await BuildNeighborsAsync(id, ct);

        DataProvenanceDto? provenance = null;
        var dataSet = await _dataSets.GetByIdAsync(parcel.DataSetVersionId, ct);
        if (dataSet is not null)
        {
            provenance = new DataProvenanceDto(
                dataSet.Id, dataSet.SourceName, dataSet.SourceVersion,
                dataSet.ImportedAt, dataSet.Status.ToString());
        }

        return new ParcelDetailDto(
            parcel.Id,
            parcel.CadastralReference,
            parcel.CityCode,
            parcel.CityName,
            parcel.Section,
            parcel.Number,
            parcel.Address,
            parcel.AreaSquareMeters,
            parcel.EffectiveZoneCode,
            parcel.CurrentBuildingFootprintSquareMeters,
            _geometry.ToWgs84(parcel.Geometry),
            provenance,
            neighbors);
    }

    public Task<IReadOnlyList<NeighborDto>> GetNeighborsAsync(Guid id, CancellationToken ct)
        => BuildNeighborsAsync(id, ct);

    private async Task<IReadOnlyList<NeighborDto>> BuildNeighborsAsync(Guid id, CancellationToken ct)
    {
        var relations = await _parcels.GetRelationsForAsync(id, ct);
        if (relations.Count == 0)
            return Array.Empty<NeighborDto>();

        var neighborIds = relations
            .Select(r => r.SourceParcelId == id ? r.TargetParcelId : r.SourceParcelId)
            .Distinct()
            .ToList();

        var neighborParcels = (await _parcels.GetByIdsAsync(neighborIds, ct))
            .ToDictionary(p => p.Id);

        var result = new List<NeighborDto>();
        foreach (var relation in relations)
        {
            var otherId = relation.SourceParcelId == id ? relation.TargetParcelId : relation.SourceParcelId;
            neighborParcels.TryGetValue(otherId, out var other);
            result.Add(new NeighborDto(
                otherId,
                other?.CadastralReference ?? string.Empty,
                relation.RelationType.ToString(),
                relation.SharedBoundaryMeters));
        }

        return result;
    }
}
