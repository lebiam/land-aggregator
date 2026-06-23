using System.Text.Json;
using LandAggregator.Application.Abstractions;
using LandAggregator.Application.Analysis;
using LandAggregator.Application.Common;
using LandAggregator.Domain.Analysis;
using LandAggregator.Domain.Feasibility;
using LandAggregator.Domain.Scoring;

namespace LandAggregator.Application.Feasibility;

/// <summary>Computes, persists and reads feasibility scenarios. Results are never overwritten.</summary>
public sealed class FeasibilityAppService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = false,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly LandUnitAnalysisProvider _analysisProvider;
    private readonly OpportunityScoringService _scoring;
    private readonly FeasibilityService _feasibility;
    private readonly IFeasibilityScenarioRepository _scenarios;
    private readonly IUnitOfWork _unitOfWork;

    public FeasibilityAppService(
        LandUnitAnalysisProvider analysisProvider,
        OpportunityScoringService scoring,
        FeasibilityService feasibility,
        IFeasibilityScenarioRepository scenarios,
        IUnitOfWork unitOfWork)
    {
        _analysisProvider = analysisProvider;
        _scoring = scoring;
        _feasibility = feasibility;
        _scenarios = scenarios;
        _unitOfWork = unitOfWork;
    }

    public async Task<FeasibilityScenarioDto> ComputeAndPersistAsync(Guid landUnitId, CancellationToken ct)
    {
        var loaded = await _analysisProvider.LoadAsync(landUnitId, ct);
        var globalScore = _scoring.Compute(loaded.Analysis).GlobalScore;
        var computation = _feasibility.Compute(loaded.Analysis, globalScore);
        var entity = BuildEntity(landUnitId, computation);

        await _scenarios.AddAsync(entity, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        return FeasibilityMapper.ToDto(entity);
    }

    public async Task<FeasibilityScenarioDto> GetLatestAsync(Guid landUnitId, CancellationToken ct)
    {
        var latest = await _scenarios.GetLatestAsync(landUnitId, ct)
            ?? throw new NotFoundException($"Aucun scénario de faisabilité pour l'assiette {landUnitId}.");
        return FeasibilityMapper.ToDto(latest);
    }

    public static FeasibilityScenario BuildEntity(Guid landUnitId, FeasibilityComputation c) => new()
    {
        LandUnitId = landUnitId,
        EstimatedBuildableFloorAreaSquareMeters = c.EstimatedBuildableFloorAreaSquareMeters,
        EstimatedHousingCount = c.EstimatedHousingCount,
        EstimatedParkingCount = c.EstimatedParkingCount,
        RiskLevel = c.RiskLevel,
        AssumptionsJson = JsonSerializer.Serialize(c.Assumptions, JsonOptions),
        CalculationVersion = c.CalculationVersion,
        CreatedAt = DateTimeOffset.UtcNow
    };
}
