using LandAggregator.Domain.DataSets;
using LandAggregator.Domain.Feasibility;
using LandAggregator.Domain.LandUnits;
using LandAggregator.Domain.Notes;
using LandAggregator.Domain.Parcels;
using LandAggregator.Domain.Scoring;
using LandAggregator.Domain.Zoning;

namespace LandAggregator.Application.Abstractions;

/// <summary>Optional spatial / attribute filters for listing parcels.</summary>
public sealed record ParcelFilter(
    double? MinLon = null,
    double? MinLat = null,
    double? MaxLon = null,
    double? MaxLat = null,
    string? ZoneCode = null,
    string? CityCode = null)
{
    public bool HasBoundingBox => MinLon.HasValue && MinLat.HasValue && MaxLon.HasValue && MaxLat.HasValue;
}

public interface IParcelRepository
{
    Task<IReadOnlyList<Parcel>> ListAsync(ParcelFilter filter, CancellationToken ct);
    Task<Parcel?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<IReadOnlyList<Parcel>> GetByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken ct);
    Task<IReadOnlyList<ParcelRelation>> GetRelationsForAsync(Guid parcelId, CancellationToken ct);
}

public interface IZoningRepository
{
    Task<IReadOnlyList<ZoningProfile>> ListAsync(CancellationToken ct);
}

public sealed record LandUnitListFilter(
    LandUnitStatus? Status = null,
    decimal? MinScore = null,
    decimal? MaxScore = null,
    int Page = 1,
    int PageSize = 20);

public interface ILandUnitRepository
{
    Task AddAsync(LandUnit landUnit, CancellationToken ct);
    Task<LandUnit?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<IReadOnlyList<LandUnit>> ListAsync(LandUnitStatus? status, CancellationToken ct);
}

public interface IOpportunityScoreRepository
{
    Task AddAsync(OpportunityScore score, CancellationToken ct);
    Task<OpportunityScore?> GetLatestAsync(Guid landUnitId, CancellationToken ct);
    Task<IReadOnlyDictionary<Guid, OpportunityScore>> GetLatestForAsync(
        IReadOnlyCollection<Guid> landUnitIds, CancellationToken ct);
}

public interface IFeasibilityScenarioRepository
{
    Task AddAsync(FeasibilityScenario scenario, CancellationToken ct);
    Task<FeasibilityScenario?> GetLatestAsync(Guid landUnitId, CancellationToken ct);
}

public interface IOpportunityNoteRepository
{
    Task AddAsync(OpportunityNote note, CancellationToken ct);
    Task<OpportunityNote?> GetLatestAsync(Guid landUnitId, CancellationToken ct);
}

public interface IDataSetVersionRepository
{
    Task<DataSetVersion?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<DataSetVersion?> GetCurrentAsync(CancellationToken ct);
}

/// <summary>Transactional boundary for a unit of work.</summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken ct);
}
