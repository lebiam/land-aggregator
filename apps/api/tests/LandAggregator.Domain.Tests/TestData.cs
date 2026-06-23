using LandAggregator.Domain.Analysis;

namespace LandAggregator.Domain.Tests;

/// <summary>Helpers to build deterministic analysis inputs reflecting the V0 zoning profiles.</summary>
internal static class TestData
{
    // V0 seed zoning profiles (see docs/memory/01-domain-model.md).
    public static (int Score, decimal Coef) Zone(string code) => code switch
    {
        "UA" => (90, 1.20m),
        "UB" => (75, 0.90m),
        "UC" => (60, 0.60m),
        _ => (40, 0.40m) // UNKNOWN
    };

    public static ParcelAnalysisInput Parcel(string zoneCode, decimal area, string? reference = null)
    {
        var (score, coef) = Zone(zoneCode);
        return new ParcelAnalysisInput(
            ParcelId: Guid.NewGuid(),
            CadastralReference: reference ?? $"{zoneCode}-{area:0}",
            AreaSquareMeters: area,
            ZoneCode: zoneCode,
            ZoneUrbanPlanningScore: score,
            ZoneFloorAreaCoefficient: coef);
    }

    public static LandUnitAnalysis Analysis(params ParcelAnalysisInput[] parcels)
        => new(parcels.Sum(p => p.AreaSquareMeters), parcels);

    public static LandUnitAnalysis Analysis(decimal totalArea, params ParcelAnalysisInput[] parcels)
        => new(totalArea, parcels);
}
