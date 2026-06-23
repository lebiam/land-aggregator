using LandAggregator.Application.Abstractions;
using LandAggregator.Application.Common;
using LandAggregator.Domain.Analysis;
using LandAggregator.Domain.LandUnits;
using LandAggregator.Domain.Parcels;
using LandAggregator.Domain.Zoning;

namespace LandAggregator.Application.Analysis;

/// <summary>Loaded LandUnit context (unit, member parcels, derived analysis inputs).</summary>
public sealed record LoadedLandUnit(
    LandUnit Unit,
    IReadOnlyList<Parcel> Parcels,
    LandUnitAnalysis Analysis);

/// <summary>
/// Loads a LandUnit with its parcels and zoning and builds the deterministic
/// <see cref="LandUnitAnalysis"/> consumed by scoring, feasibility and note generation.
/// </summary>
public sealed class LandUnitAnalysisProvider
{
    private readonly ILandUnitRepository _landUnits;
    private readonly IParcelRepository _parcels;
    private readonly IZoningRepository _zoning;

    public LandUnitAnalysisProvider(
        ILandUnitRepository landUnits, IParcelRepository parcels, IZoningRepository zoning)
    {
        _landUnits = landUnits;
        _parcels = parcels;
        _zoning = zoning;
    }

    public async Task<LoadedLandUnit> LoadAsync(Guid landUnitId, CancellationToken ct)
    {
        var unit = await _landUnits.GetByIdAsync(landUnitId, ct)
            ?? throw new NotFoundException($"Assiette foncière introuvable : {landUnitId}.");

        var ids = unit.Parcels.Select(p => p.ParcelId).ToList();
        var parcels = await _parcels.GetByIdsAsync(ids, ct);
        var zoning = (await _zoning.ListAsync(ct)).ToDictionary(z => z.ZoneCode, StringComparer.OrdinalIgnoreCase);

        var inputs = parcels.Select(p =>
        {
            var profile = ResolveProfile(zoning, p.EffectiveZoneCode);
            return new ParcelAnalysisInput(
                p.Id,
                p.CadastralReference,
                p.AreaSquareMeters,
                p.EffectiveZoneCode,
                profile.UrbanPlanningScore,
                profile.BuildableFloorAreaCoefficient);
        }).ToList();

        var analysis = new LandUnitAnalysis(unit.TotalAreaSquareMeters, inputs);
        return new LoadedLandUnit(unit, parcels, analysis);
    }

    private static ZoningProfile ResolveProfile(IReadOnlyDictionary<string, ZoningProfile> zoning, string code)
    {
        if (zoning.TryGetValue(code, out var profile))
            return profile;
        if (zoning.TryGetValue(ZoningProfile.UnknownZoneCode, out var unknown))
            return unknown;
        throw new NotFoundException(
            "Aucun profil de zonage n'est disponible (le profil UNKNOWN est requis).");
    }
}
