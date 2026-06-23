using FluentValidation;
using LandAggregator.Application.Abstractions;
using LandAggregator.Application.Common;
using LandAggregator.Application.Feasibility;
using LandAggregator.Application.Geometry;
using LandAggregator.Application.Notes;
using LandAggregator.Application.Scoring;
using LandAggregator.Domain.LandUnits;
using LandAggregator.Domain.Parcels;

namespace LandAggregator.Application.LandUnits;

/// <summary>
/// Orchestrates LandUnit creation and reads. Geometry is reconstructed server-side from the
/// selected parcels; contiguity is enforced (HTTP 422 on failure). See US-005 and prompt §11.
/// </summary>
public sealed class LandUnitService
{
    private readonly IValidator<CreateLandUnitRequest> _validator;
    private readonly IParcelRepository _parcels;
    private readonly ILandUnitRepository _landUnits;
    private readonly IOpportunityScoreRepository _scores;
    private readonly IFeasibilityScenarioRepository _scenarios;
    private readonly IOpportunityNoteRepository _notes;
    private readonly IGeometryService _geometry;
    private readonly IUnitOfWork _unitOfWork;

    public LandUnitService(
        IValidator<CreateLandUnitRequest> validator,
        IParcelRepository parcels,
        ILandUnitRepository landUnits,
        IOpportunityScoreRepository scores,
        IFeasibilityScenarioRepository scenarios,
        IOpportunityNoteRepository notes,
        IGeometryService geometry,
        IUnitOfWork unitOfWork)
    {
        _validator = validator;
        _parcels = parcels;
        _landUnits = landUnits;
        _scores = scores;
        _scenarios = scenarios;
        _notes = notes;
        _geometry = geometry;
        _unitOfWork = unitOfWork;
    }

    public async Task<LandUnitDetailDto> CreateAsync(CreateLandUnitRequest request, CancellationToken ct)
    {
        var validation = await _validator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            throw new InputValidationException(ToErrors(validation));

        var parcels = await _parcels.GetByIdsAsync(request.ParcelIds, ct);
        if (parcels.Count != request.ParcelIds.Count)
        {
            var found = parcels.Select(p => p.Id).ToHashSet();
            var missing = request.ParcelIds.Where(id => !found.Contains(id)).ToList();
            throw new NotFoundException(
                $"Parcelle(s) introuvable(s) : {string.Join(", ", missing)}.");
        }

        // Contiguity is enforced on the geometry (the final source of truth).
        var identified = parcels.Select(p => new IdentifiedGeometry(p.Id, p.Geometry)).ToList();
        var contiguity = _geometry.CheckContiguity(identified);
        if (!contiguity.IsContiguous)
            throw new NotContiguousException(contiguity.BreakingParcelIds);

        var union = _geometry.Union(parcels.Select(p => (NetTopologySuite.Geometries.Geometry)p.Geometry).ToList());
        var totalArea = _geometry.AreaSquareMeters(union);

        var now = DateTimeOffset.UtcNow;
        var landUnit = new LandUnit
        {
            Name = request.Name.Trim(),
            Status = LandUnitStatus.Draft,
            Geometry = union,
            TotalAreaSquareMeters = totalArea,
            ParcelCount = parcels.Count,
            CreatedBy = "local-dev",
            CreatedAt = now,
            UpdatedAt = now,
            Parcels = parcels.Select(p => new LandUnitParcel { ParcelId = p.Id, AddedAt = now }).ToList()
        };

        await _landUnits.AddAsync(landUnit, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return MapDetail(landUnit, parcels, latestScore: null, latestFeasibility: null, latestNote: null);
    }

    public async Task<LandUnitDetailDto> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var landUnit = await _landUnits.GetByIdAsync(id, ct)
            ?? throw new NotFoundException($"Assiette foncière introuvable : {id}.");

        var parcelIds = landUnit.Parcels.Select(p => p.ParcelId).ToList();
        var parcels = await _parcels.GetByIdsAsync(parcelIds, ct);

        var score = await _scores.GetLatestAsync(id, ct);
        var feasibility = await _scenarios.GetLatestAsync(id, ct);
        var note = await _notes.GetLatestAsync(id, ct);

        return MapDetail(
            landUnit,
            parcels,
            score is null ? null : ScoreMapper.ToDto(score),
            feasibility is null ? null : FeasibilityMapper.ToDto(feasibility),
            note is null ? null : NoteMapper.ToDto(note));
    }

    public async Task<LandUnitDetailDto> UpdateStatusAsync(
        Guid id, UpdateLandUnitStatusRequest request, CancellationToken ct)
    {
        if (!Enum.TryParse<LandUnitStatus>(request.Status, ignoreCase: true, out var status)
            || !Enum.IsDefined(status))
        {
            throw new InputValidationException(new Dictionary<string, string[]>
            {
                ["status"] = new[] { $"Statut invalide : '{request.Status}'." }
            });
        }

        var landUnit = await _landUnits.GetByIdAsync(id, ct)
            ?? throw new NotFoundException($"Assiette foncière introuvable : {id}.");

        landUnit.Status = status;
        landUnit.UpdatedAt = DateTimeOffset.UtcNow;
        await _unitOfWork.SaveChangesAsync(ct);

        return await GetByIdAsync(id, ct);
    }

    public async Task<PagedResult<LandUnitSummaryDto>> ListAsync(LandUnitListFilter filter, CancellationToken ct)
    {
        var units = await _landUnits.ListAsync(filter.Status, ct);
        var latestScores = await _scores.GetLatestForAsync(units.Select(u => u.Id).ToList(), ct);

        var query = units.Select(u =>
        {
            latestScores.TryGetValue(u.Id, out var score);
            return new LandUnitSummaryDto(
                u.Id, u.Name, u.Status.ToString(), u.TotalAreaSquareMeters,
                u.ParcelCount, u.CreatedAt, score?.GlobalScore);
        });

        if (filter.MinScore.HasValue)
            query = query.Where(s => s.LatestGlobalScore.HasValue && s.LatestGlobalScore >= filter.MinScore);
        if (filter.MaxScore.HasValue)
            query = query.Where(s => s.LatestGlobalScore.HasValue && s.LatestGlobalScore <= filter.MaxScore);

        var ordered = query.OrderByDescending(s => s.CreatedAt).ToList();
        var page = Math.Max(1, filter.Page);
        var pageSize = Math.Clamp(filter.PageSize, 1, 200);
        var items = ordered.Skip((page - 1) * pageSize).Take(pageSize).ToList();

        return new PagedResult<LandUnitSummaryDto>(items, page, pageSize, ordered.Count);
    }

    private LandUnitDetailDto MapDetail(
        LandUnit unit,
        IReadOnlyList<Parcel> parcels,
        ScoreDto? latestScore,
        FeasibilityScenarioDto? latestFeasibility,
        OpportunityNoteDto? latestNote)
    {
        var parcelDtos = parcels
            .Select(p => new LandUnitParcelDto(
                p.Id, p.CadastralReference, p.AreaSquareMeters, p.EffectiveZoneCode, p.CityName))
            .ToList();

        return new LandUnitDetailDto(
            unit.Id,
            unit.Name,
            unit.Status.ToString(),
            unit.TotalAreaSquareMeters,
            unit.ParcelCount,
            unit.CreatedAt,
            unit.UpdatedAt,
            unit.CreatedBy,
            _geometry.ToWgs84(unit.Geometry),
            parcelDtos,
            latestScore,
            latestFeasibility,
            latestNote);
    }

    private static IReadOnlyDictionary<string, string[]> ToErrors(FluentValidation.Results.ValidationResult result)
        => result.Errors
            .GroupBy(e => e.PropertyName)
            .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
}
