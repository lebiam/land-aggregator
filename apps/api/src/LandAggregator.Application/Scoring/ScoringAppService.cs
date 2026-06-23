using System.Text.Json;
using LandAggregator.Application.Abstractions;
using LandAggregator.Application.Analysis;
using LandAggregator.Application.Common;
using LandAggregator.Domain.Analysis;
using LandAggregator.Domain.Scoring;

namespace LandAggregator.Application.Scoring;

/// <summary>Computes, persists and reads opportunity scores. Results are never overwritten.</summary>
public sealed class ScoringAppService
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = false };

    private readonly LandUnitAnalysisProvider _analysisProvider;
    private readonly OpportunityScoringService _scoring;
    private readonly IOpportunityScoreRepository _scores;
    private readonly IUnitOfWork _unitOfWork;

    public ScoringAppService(
        LandUnitAnalysisProvider analysisProvider,
        OpportunityScoringService scoring,
        IOpportunityScoreRepository scores,
        IUnitOfWork unitOfWork)
    {
        _analysisProvider = analysisProvider;
        _scoring = scoring;
        _scores = scores;
        _unitOfWork = unitOfWork;
    }

    public async Task<ScoreDto> ComputeAndPersistAsync(Guid landUnitId, CancellationToken ct)
    {
        var loaded = await _analysisProvider.LoadAsync(landUnitId, ct);
        var entity = BuildEntity(landUnitId, loaded.Analysis, _scoring.Compute(loaded.Analysis));
        await _scores.AddAsync(entity, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        return ScoreMapper.ToDto(entity);
    }

    public async Task<ScoreDto> GetLatestAsync(Guid landUnitId, CancellationToken ct)
    {
        var latest = await _scores.GetLatestAsync(landUnitId, ct)
            ?? throw new NotFoundException($"Aucun score pour l'assiette {landUnitId}.");
        return ScoreMapper.ToDto(latest);
    }

    /// <summary>Builds (without persisting) a score entity from a pre-loaded analysis.</summary>
    public static OpportunityScore BuildEntity(Guid landUnitId, LandUnitAnalysis analysis, ScoreComputation c)
    {
        var snapshot = JsonSerializer.Serialize(new
        {
            totalAreaSquareMeters = c.TotalAreaSquareMeters,
            estimatedFloorAreaSquareMeters = c.EstimatedFloorAreaSquareMeters,
            parcelCount = c.ParcelCount,
            distinctZoneCount = c.DistinctZoneCount,
            parcels = analysis.Parcels.Select(p => new
            {
                p.ParcelId,
                p.CadastralReference,
                p.AreaSquareMeters,
                p.ZoneCode,
                p.ZoneUrbanPlanningScore,
                p.ZoneFloorAreaCoefficient
            }),
            components = new
            {
                c.UrbanPlanningScore,
                c.GeometryScore,
                c.ParcelAssemblyScore,
                c.FinancialPotentialScore,
                c.LocationScore,
                c.RiskScore
            }
        }, JsonOptions);

        return new OpportunityScore
        {
            LandUnitId = landUnitId,
            GlobalScore = c.GlobalScore,
            UrbanPlanningScore = c.UrbanPlanningScore,
            GeometryScore = c.GeometryScore,
            LocationScore = c.LocationScore,
            ParcelAssemblyScore = c.ParcelAssemblyScore,
            FinancialPotentialScore = c.FinancialPotentialScore,
            RiskScore = c.RiskScore,
            Explanation = c.Explanation,
            CalculationVersion = c.CalculationVersion,
            InputsSnapshotJson = snapshot,
            CreatedAt = DateTimeOffset.UtcNow
        };
    }
}
