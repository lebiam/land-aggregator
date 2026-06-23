using LandAggregator.Application.Abstractions;
using LandAggregator.Domain.DataSets;
using LandAggregator.Domain.Feasibility;
using LandAggregator.Domain.LandUnits;
using LandAggregator.Domain.Notes;
using LandAggregator.Domain.Parcels;
using LandAggregator.Domain.Scoring;
using LandAggregator.Domain.Zoning;

namespace LandAggregator.Application.Tests;

internal sealed class FakeParcelRepository : IParcelRepository
{
    private readonly Dictionary<Guid, Parcel> _parcels;
    public FakeParcelRepository(IEnumerable<Parcel> parcels) => _parcels = parcels.ToDictionary(p => p.Id);

    public Task<IReadOnlyList<Parcel>> ListAsync(ParcelFilter filter, CancellationToken ct)
        => Task.FromResult<IReadOnlyList<Parcel>>(_parcels.Values.ToList());

    public Task<Parcel?> GetByIdAsync(Guid id, CancellationToken ct)
        => Task.FromResult(_parcels.GetValueOrDefault(id));

    public Task<IReadOnlyList<Parcel>> GetByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken ct)
        => Task.FromResult<IReadOnlyList<Parcel>>(ids.Where(_parcels.ContainsKey).Select(id => _parcels[id]).ToList());

    public Task<IReadOnlyList<ParcelRelation>> GetRelationsForAsync(Guid parcelId, CancellationToken ct)
        => Task.FromResult<IReadOnlyList<ParcelRelation>>(Array.Empty<ParcelRelation>());
}

internal sealed class FakeLandUnitRepository : ILandUnitRepository
{
    public readonly Dictionary<Guid, LandUnit> Store = new();

    public Task AddAsync(LandUnit landUnit, CancellationToken ct)
    {
        Store[landUnit.Id] = landUnit;
        return Task.CompletedTask;
    }

    public Task<LandUnit?> GetByIdAsync(Guid id, CancellationToken ct)
        => Task.FromResult(Store.GetValueOrDefault(id));

    public Task<IReadOnlyList<LandUnit>> ListAsync(LandUnitStatus? status, CancellationToken ct)
        => Task.FromResult<IReadOnlyList<LandUnit>>(
            Store.Values.Where(u => status is null || u.Status == status).ToList());
}

internal sealed class FakeScoreRepository : IOpportunityScoreRepository
{
    public readonly List<OpportunityScore> Store = new();
    public Task AddAsync(OpportunityScore score, CancellationToken ct) { Store.Add(score); return Task.CompletedTask; }
    public Task<OpportunityScore?> GetLatestAsync(Guid landUnitId, CancellationToken ct)
        => Task.FromResult(Store.Where(s => s.LandUnitId == landUnitId).OrderByDescending(s => s.CreatedAt).FirstOrDefault());
    public Task<IReadOnlyDictionary<Guid, OpportunityScore>> GetLatestForAsync(IReadOnlyCollection<Guid> ids, CancellationToken ct)
        => Task.FromResult<IReadOnlyDictionary<Guid, OpportunityScore>>(
            Store.Where(s => ids.Contains(s.LandUnitId))
                 .GroupBy(s => s.LandUnitId)
                 .ToDictionary(g => g.Key, g => g.OrderByDescending(s => s.CreatedAt).First()));
}

internal sealed class FakeFeasibilityRepository : IFeasibilityScenarioRepository
{
    public readonly List<FeasibilityScenario> Store = new();
    public Task AddAsync(FeasibilityScenario s, CancellationToken ct) { Store.Add(s); return Task.CompletedTask; }
    public Task<FeasibilityScenario?> GetLatestAsync(Guid landUnitId, CancellationToken ct)
        => Task.FromResult(Store.Where(s => s.LandUnitId == landUnitId).OrderByDescending(s => s.CreatedAt).FirstOrDefault());
}

internal sealed class FakeNoteRepository : IOpportunityNoteRepository
{
    public readonly List<OpportunityNote> Store = new();
    public Task AddAsync(OpportunityNote n, CancellationToken ct) { Store.Add(n); return Task.CompletedTask; }
    public Task<OpportunityNote?> GetLatestAsync(Guid landUnitId, CancellationToken ct)
        => Task.FromResult(Store.Where(n => n.LandUnitId == landUnitId).OrderByDescending(n => n.GeneratedAt).FirstOrDefault());
}

internal sealed class FakeDataSetVersionRepository : IDataSetVersionRepository
{
    private readonly DataSetVersion _current;
    public FakeDataSetVersionRepository(DataSetVersion current) => _current = current;
    public Task<DataSetVersion?> GetByIdAsync(Guid id, CancellationToken ct)
        => Task.FromResult<DataSetVersion?>(_current.Id == id ? _current : null);
    public Task<DataSetVersion?> GetCurrentAsync(CancellationToken ct) => Task.FromResult<DataSetVersion?>(_current);
}

internal sealed class FakeZoningRepository : IZoningRepository
{
    public Task<IReadOnlyList<ZoningProfile>> ListAsync(CancellationToken ct)
        => Task.FromResult<IReadOnlyList<ZoningProfile>>(new[]
        {
            new ZoningProfile { ZoneCode = "UA", DisplayName = "UA", UrbanPlanningScore = 90, BuildableFloorAreaCoefficient = 1.20m, IsFavorable = true },
            new ZoningProfile { ZoneCode = "UB", DisplayName = "UB", UrbanPlanningScore = 75, BuildableFloorAreaCoefficient = 0.90m, IsFavorable = true },
            new ZoningProfile { ZoneCode = "UC", DisplayName = "UC", UrbanPlanningScore = 60, BuildableFloorAreaCoefficient = 0.60m, IsFavorable = false },
            new ZoningProfile { ZoneCode = "UNKNOWN", DisplayName = "Inconnu", UrbanPlanningScore = 40, BuildableFloorAreaCoefficient = 0.40m, IsFavorable = false }
        });
}

internal sealed class FakeUnitOfWork : IUnitOfWork
{
    public int SaveCount { get; private set; }
    public Task<int> SaveChangesAsync(CancellationToken ct) { SaveCount++; return Task.FromResult(0); }
}
