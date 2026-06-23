using System.Globalization;
using LandAggregator.Application.Abstractions;
using LandAggregator.Application.Parcels;
using Microsoft.AspNetCore.Mvc;

namespace LandAggregator.Api.Controllers;

[ApiController]
[Route("api/parcels")]
[Produces("application/json")]
public sealed class ParcelsController : ControllerBase
{
    private readonly ParcelQueryService _parcels;

    public ParcelsController(ParcelQueryService parcels) => _parcels = parcels;

    /// <summary>Parcelles en GeoJSON (EPSG:4326). Filtres optionnels : bbox, zoneCode, cityCode.</summary>
    [HttpGet]
    public async Task<IActionResult> GetParcels(
        [FromQuery] string? bbox,
        [FromQuery] string? zoneCode,
        [FromQuery] string? cityCode,
        CancellationToken ct)
    {
        var filter = BuildFilter(bbox, zoneCode, cityCode);
        var collection = await _parcels.GetFeatureCollectionAsync(filter, ct);
        return Ok(collection);
    }

    /// <summary>Fiche détaillée d'une parcelle (géométrie GeoJSON, provenance, voisins).</summary>
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ParcelDetailDto>> GetParcel(Guid id, CancellationToken ct)
        => Ok(await _parcels.GetDetailAsync(id, ct));

    /// <summary>Parcelles voisines (type de relation, frontière commune si disponible).</summary>
    [HttpGet("{id:guid}/neighbors")]
    public async Task<ActionResult<IReadOnlyList<NeighborDto>>> GetNeighbors(Guid id, CancellationToken ct)
        => Ok(await _parcels.GetNeighborsAsync(id, ct));

    private static ParcelFilter BuildFilter(string? bbox, string? zoneCode, string? cityCode)
    {
        if (string.IsNullOrWhiteSpace(bbox))
            return new ParcelFilter(ZoneCode: zoneCode, CityCode: cityCode);

        var parts = bbox.Split(',', StringSplitOptions.TrimEntries);
        if (parts.Length == 4
            && double.TryParse(parts[0], NumberStyles.Float, CultureInfo.InvariantCulture, out var minLon)
            && double.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var minLat)
            && double.TryParse(parts[2], NumberStyles.Float, CultureInfo.InvariantCulture, out var maxLon)
            && double.TryParse(parts[3], NumberStyles.Float, CultureInfo.InvariantCulture, out var maxLat))
        {
            return new ParcelFilter(minLon, minLat, maxLon, maxLat, zoneCode, cityCode);
        }

        return new ParcelFilter(ZoneCode: zoneCode, CityCode: cityCode);
    }
}
