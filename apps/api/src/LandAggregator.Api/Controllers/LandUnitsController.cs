using LandAggregator.Application.Abstractions;
using LandAggregator.Application.Feasibility;
using LandAggregator.Application.LandUnits;
using LandAggregator.Application.Notes;
using LandAggregator.Application.Scoring;
using LandAggregator.Domain.LandUnits;
using Microsoft.AspNetCore.Mvc;

namespace LandAggregator.Api.Controllers;

[ApiController]
[Route("api/land-units")]
[Produces("application/json")]
public sealed class LandUnitsController : ControllerBase
{
    private readonly LandUnitService _landUnits;
    private readonly ScoringAppService _scoring;
    private readonly FeasibilityAppService _feasibility;
    private readonly NoteAppService _notes;

    public LandUnitsController(
        LandUnitService landUnits,
        ScoringAppService scoring,
        FeasibilityAppService feasibility,
        NoteAppService notes)
    {
        _landUnits = landUnits;
        _scoring = scoring;
        _feasibility = feasibility;
        _notes = notes;
    }

    /// <summary>Crée une assiette foncière à partir de parcelles contiguës (422 si non contiguës).</summary>
    [HttpPost]
    public async Task<ActionResult<LandUnitDetailDto>> Create(
        [FromBody] CreateLandUnitRequest request, CancellationToken ct)
    {
        var created = await _landUnits.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>Liste paginée des assiettes (filtres : status, minScore, maxScore).</summary>
    [HttpGet]
    public async Task<ActionResult<PagedResult<LandUnitSummaryDto>>> List(
        [FromQuery] string? status,
        [FromQuery] decimal? minScore,
        [FromQuery] decimal? maxScore,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        LandUnitStatus? parsedStatus = null;
        if (!string.IsNullOrWhiteSpace(status))
        {
            if (!Enum.TryParse<LandUnitStatus>(status, true, out var s))
                return BadRequest(new { message = $"Statut invalide : '{status}'." });
            parsedStatus = s;
        }

        var result = await _landUnits.ListAsync(
            new LandUnitListFilter(parsedStatus, minScore, maxScore, page, pageSize), ct);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<LandUnitDetailDto>> GetById(Guid id, CancellationToken ct)
        => Ok(await _landUnits.GetByIdAsync(id, ct));

    /// <summary>Modifie uniquement le statut de l'assiette.</summary>
    [HttpPatch("{id:guid}/status")]
    public async Task<ActionResult<LandUnitDetailDto>> UpdateStatus(
        Guid id, [FromBody] UpdateLandUnitStatusRequest request, CancellationToken ct)
        => Ok(await _landUnits.UpdateStatusAsync(id, request, ct));

    [HttpPost("{id:guid}/score")]
    public async Task<ActionResult<ScoreDto>> ComputeScore(Guid id, CancellationToken ct)
    {
        var score = await _scoring.ComputeAndPersistAsync(id, ct);
        return StatusCode(StatusCodes.Status201Created, score);
    }

    [HttpGet("{id:guid}/scores/latest")]
    public async Task<ActionResult<ScoreDto>> GetLatestScore(Guid id, CancellationToken ct)
        => Ok(await _scoring.GetLatestAsync(id, ct));

    [HttpPost("{id:guid}/feasibility")]
    public async Task<ActionResult<FeasibilityScenarioDto>> ComputeFeasibility(Guid id, CancellationToken ct)
    {
        var scenario = await _feasibility.ComputeAndPersistAsync(id, ct);
        return StatusCode(StatusCodes.Status201Created, scenario);
    }

    [HttpGet("{id:guid}/feasibility/latest")]
    public async Task<ActionResult<FeasibilityScenarioDto>> GetLatestFeasibility(Guid id, CancellationToken ct)
        => Ok(await _feasibility.GetLatestAsync(id, ct));

    [HttpPost("{id:guid}/opportunity-note")]
    public async Task<ActionResult<OpportunityNoteDto>> GenerateNote(Guid id, CancellationToken ct)
    {
        var note = await _notes.GenerateAsync(id, ct);
        return StatusCode(StatusCodes.Status201Created, note);
    }

    [HttpGet("{id:guid}/opportunity-note/latest")]
    public async Task<ActionResult<OpportunityNoteDto>> GetLatestNote(Guid id, CancellationToken ct)
        => Ok(await _notes.GetLatestAsync(id, ct));
}
