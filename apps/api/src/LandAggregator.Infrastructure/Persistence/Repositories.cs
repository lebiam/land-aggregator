using LandAggregator.Application.Abstractions;
using LandAggregator.Domain.DataSets;
using LandAggregator.Domain.Feasibility;
using LandAggregator.Domain.LandUnits;
using LandAggregator.Domain.Notes;
using LandAggregator.Domain.Parcels;
using LandAggregator.Domain.Scoring;
using LandAggregator.Domain.Zoning;
using Microsoft.EntityFrameworkCore;

namespace LandAggregator.Infrastructure.Persistence;

internal sealed class EfParcelRepository : IParcelRepository
{
    private readonly AppDbContext _db;
    public EfParcelRepository(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<Parcel>> ListAsync(ParcelFilter filter, CancellationToken ct)
    {
        var query = _db.Parcels.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.ZoneCode))
            query = query.Where(p => p.ZoneCode == filter.ZoneCode);
        if (!string.IsNullOrWhiteSpace(filter.CityCode))
            query = query.Where(p => p.CityCode == filter.CityCode);

        return await query.OrderBy(p => p.CadastralReference).ToListAsync(ct);
    }

    public async Task<Parcel?> GetByIdAsync(Guid id, CancellationToken ct)
        => await _db.Parcels.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<IReadOnlyList<Parcel>> GetByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken ct)
    {
        var idList = ids.Distinct().ToList();
        return await _db.Parcels.AsNoTracking().Where(p => idList.Contains(p.Id)).ToListAsync(ct);
    }

    public async Task<IReadOnlyList<ParcelRelation>> GetRelationsForAsync(Guid parcelId, CancellationToken ct)
        => await _db.ParcelRelations.AsNoTracking()
            .Where(r => r.SourceParcelId == parcelId || r.TargetParcelId == parcelId)
            .ToListAsync(ct);
}

internal sealed class EfZoningRepository : IZoningRepository
{
    private readonly AppDbContext _db;
    public EfZoningRepository(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<ZoningProfile>> ListAsync(CancellationToken ct)
        => await _db.ZoningProfiles.AsNoTracking().ToListAsync(ct);
}

internal sealed class EfLandUnitRepository : ILandUnitRepository
{
    private readonly AppDbContext _db;
    public EfLandUnitRepository(AppDbContext db) => _db = db;

    public async Task AddAsync(LandUnit landUnit, CancellationToken ct)
        => await _db.LandUnits.AddAsync(landUnit, ct);

    public async Task<LandUnit?> GetByIdAsync(Guid id, CancellationToken ct)
        => await _db.LandUnits.Include(u => u.Parcels).FirstOrDefaultAsync(u => u.Id == id, ct);

    public async Task<IReadOnlyList<LandUnit>> ListAsync(LandUnitStatus? status, CancellationToken ct)
    {
        var query = _db.LandUnits.AsNoTracking().Include(u => u.Parcels).AsQueryable();
        if (status is not null)
            query = query.Where(u => u.Status == status);
        return await query.OrderByDescending(u => u.CreatedAt).ToListAsync(ct);
    }
}

internal sealed class EfOpportunityScoreRepository : IOpportunityScoreRepository
{
    private readonly AppDbContext _db;
    public EfOpportunityScoreRepository(AppDbContext db) => _db = db;

    public async Task AddAsync(OpportunityScore score, CancellationToken ct)
        => await _db.OpportunityScores.AddAsync(score, ct);

    public async Task<OpportunityScore?> GetLatestAsync(Guid landUnitId, CancellationToken ct)
        => await _db.OpportunityScores.AsNoTracking()
            .Where(s => s.LandUnitId == landUnitId)
            .OrderByDescending(s => s.CreatedAt)
            .FirstOrDefaultAsync(ct);

    public async Task<IReadOnlyDictionary<Guid, OpportunityScore>> GetLatestForAsync(
        IReadOnlyCollection<Guid> landUnitIds, CancellationToken ct)
    {
        var idList = landUnitIds.Distinct().ToList();
        var scores = await _db.OpportunityScores.AsNoTracking()
            .Where(s => idList.Contains(s.LandUnitId))
            .ToListAsync(ct);

        return scores
            .GroupBy(s => s.LandUnitId)
            .ToDictionary(g => g.Key, g => g.OrderByDescending(s => s.CreatedAt).First());
    }
}

internal sealed class EfFeasibilityScenarioRepository : IFeasibilityScenarioRepository
{
    private readonly AppDbContext _db;
    public EfFeasibilityScenarioRepository(AppDbContext db) => _db = db;

    public async Task AddAsync(FeasibilityScenario scenario, CancellationToken ct)
        => await _db.FeasibilityScenarios.AddAsync(scenario, ct);

    public async Task<FeasibilityScenario?> GetLatestAsync(Guid landUnitId, CancellationToken ct)
        => await _db.FeasibilityScenarios.AsNoTracking()
            .Where(s => s.LandUnitId == landUnitId)
            .OrderByDescending(s => s.CreatedAt)
            .FirstOrDefaultAsync(ct);
}

internal sealed class EfOpportunityNoteRepository : IOpportunityNoteRepository
{
    private readonly AppDbContext _db;
    public EfOpportunityNoteRepository(AppDbContext db) => _db = db;

    public async Task AddAsync(OpportunityNote note, CancellationToken ct)
        => await _db.OpportunityNotes.AddAsync(note, ct);

    public async Task<OpportunityNote?> GetLatestAsync(Guid landUnitId, CancellationToken ct)
        => await _db.OpportunityNotes.AsNoTracking()
            .Where(n => n.LandUnitId == landUnitId)
            .OrderByDescending(n => n.GeneratedAt)
            .FirstOrDefaultAsync(ct);
}

internal sealed class EfDataSetVersionRepository : IDataSetVersionRepository
{
    private readonly AppDbContext _db;
    public EfDataSetVersionRepository(AppDbContext db) => _db = db;

    public async Task<DataSetVersion?> GetByIdAsync(Guid id, CancellationToken ct)
        => await _db.DataSetVersions.AsNoTracking().FirstOrDefaultAsync(d => d.Id == id, ct);

    public async Task<DataSetVersion?> GetCurrentAsync(CancellationToken ct)
        => await _db.DataSetVersions.AsNoTracking()
            .OrderByDescending(d => d.ImportedAt)
            .FirstOrDefaultAsync(ct);
}

internal sealed class EfUnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _db;
    public EfUnitOfWork(AppDbContext db) => _db = db;
    public Task<int> SaveChangesAsync(CancellationToken ct) => _db.SaveChangesAsync(ct);
}
