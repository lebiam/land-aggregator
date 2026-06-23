using LandAggregator.Application.Abstractions;
using LandAggregator.Application.Analysis;
using LandAggregator.Application.Common;
using LandAggregator.Application.Feasibility;
using LandAggregator.Application.Scoring;
using LandAggregator.Domain.Feasibility;
using LandAggregator.Domain.Notes;
using LandAggregator.Domain.Scoring;

namespace LandAggregator.Application.Notes;

/// <summary>
/// Generates a deterministic opportunity note from the LandUnit, its score, feasibility,
/// zoning and provenance. Ensures a latest score and scenario are persisted for traceability.
/// </summary>
public sealed class NoteAppService
{
    private readonly LandUnitAnalysisProvider _analysisProvider;
    private readonly OpportunityScoringService _scoring;
    private readonly FeasibilityService _feasibility;
    private readonly IOpportunityNarrativeGenerator _narrative;
    private readonly IOpportunityScoreRepository _scores;
    private readonly IFeasibilityScenarioRepository _scenarios;
    private readonly IOpportunityNoteRepository _notes;
    private readonly IDataSetVersionRepository _dataSets;
    private readonly IUnitOfWork _unitOfWork;

    public NoteAppService(
        LandUnitAnalysisProvider analysisProvider,
        OpportunityScoringService scoring,
        FeasibilityService feasibility,
        IOpportunityNarrativeGenerator narrative,
        IOpportunityScoreRepository scores,
        IFeasibilityScenarioRepository scenarios,
        IOpportunityNoteRepository notes,
        IDataSetVersionRepository dataSets,
        IUnitOfWork unitOfWork)
    {
        _analysisProvider = analysisProvider;
        _scoring = scoring;
        _feasibility = feasibility;
        _narrative = narrative;
        _scores = scores;
        _scenarios = scenarios;
        _notes = notes;
        _dataSets = dataSets;
        _unitOfWork = unitOfWork;
    }

    public async Task<OpportunityNoteDto> GenerateAsync(Guid landUnitId, CancellationToken ct)
    {
        var loaded = await _analysisProvider.LoadAsync(landUnitId, ct);
        var analysis = loaded.Analysis;

        var scoreComputation = _scoring.Compute(analysis);
        var feasibilityComputation = _feasibility.Compute(analysis, scoreComputation.GlobalScore);

        // Persist a latest score / scenario when none exist yet (traceability).
        if (await _scores.GetLatestAsync(landUnitId, ct) is null)
            await _scores.AddAsync(ScoringAppService.BuildEntity(landUnitId, analysis, scoreComputation), ct);
        if (await _scenarios.GetLatestAsync(landUnitId, ct) is null)
            await _scenarios.AddAsync(FeasibilityAppService.BuildEntity(landUnitId, feasibilityComputation), ct);

        var provenance = await ResolveProvenanceAsync(loaded, ct);
        var localisation = ResolveLocalisation(loaded);

        var context = new NoteGenerationContext(
            LandUnitId: landUnitId,
            LandUnitName: loaded.Unit.Name,
            Localisation: localisation,
            CadastralReferences: loaded.Parcels.Select(p => p.CadastralReference).ToList(),
            TotalAreaSquareMeters: loaded.Unit.TotalAreaSquareMeters,
            DominantZoneCode: analysis.DominantZoneCode,
            Score: scoreComputation,
            Feasibility: feasibilityComputation,
            Provenance: provenance);

        var content = _narrative.Generate(context);
        var entity = NoteMapper.ToEntity(landUnitId, content);

        await _notes.AddAsync(entity, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        return NoteMapper.ToDto(entity);
    }

    public async Task<OpportunityNoteDto> GetLatestAsync(Guid landUnitId, CancellationToken ct)
    {
        var latest = await _notes.GetLatestAsync(landUnitId, ct)
            ?? throw new NotFoundException($"Aucune note pour l'assiette {landUnitId}.");
        return NoteMapper.ToDto(latest);
    }

    private static string ResolveLocalisation(LoadedLandUnit loaded)
    {
        var cities = loaded.Parcels
            .Select(p => p.CityName)
            .Where(c => !string.IsNullOrWhiteSpace(c))
            .Distinct()
            .ToList();
        return cities.Count > 0 ? string.Join(", ", cities) : "Localisation non renseignée";
    }

    private async Task<NoteDataProvenance> ResolveProvenanceAsync(LoadedLandUnit loaded, CancellationToken ct)
    {
        var dataSetId = loaded.Parcels.Select(p => p.DataSetVersionId).FirstOrDefault();
        var dataSet = dataSetId != Guid.Empty
            ? await _dataSets.GetByIdAsync(dataSetId, ct)
            : await _dataSets.GetCurrentAsync(ct);
        dataSet ??= await _dataSets.GetCurrentAsync(ct);

        return dataSet is null
            ? new NoteDataProvenance("Données de démonstration", "inconnue", DateTimeOffset.UtcNow)
            : new NoteDataProvenance(dataSet.SourceName, dataSet.SourceVersion, dataSet.ImportedAt);
    }
}
