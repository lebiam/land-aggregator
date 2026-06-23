using FluentValidation;
using LandAggregator.Application.Feasibility;
using LandAggregator.Application.Notes;
using LandAggregator.Application.Scoring;
using NetTopologySuite.Geometries;

namespace LandAggregator.Application.LandUnits;

public sealed record CreateLandUnitRequest(string Name, IReadOnlyList<Guid> ParcelIds);

public sealed record UpdateLandUnitStatusRequest(string Status);

public sealed record LandUnitParcelDto(
    Guid Id,
    string CadastralReference,
    decimal AreaSquareMeters,
    string ZoneCode,
    string CityName);

/// <summary><see cref="Geometry"/> is the union, in EPSG:4326 (GeoJSON).</summary>
public sealed record LandUnitDetailDto(
    Guid Id,
    string Name,
    string Status,
    decimal TotalAreaSquareMeters,
    int ParcelCount,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt,
    string CreatedBy,
    NetTopologySuite.Geometries.Geometry Geometry,
    IReadOnlyList<LandUnitParcelDto> Parcels,
    ScoreDto? LatestScore,
    FeasibilityScenarioDto? LatestFeasibility,
    OpportunityNoteDto? LatestNote);

public sealed record LandUnitSummaryDto(
    Guid Id,
    string Name,
    string Status,
    decimal TotalAreaSquareMeters,
    int ParcelCount,
    DateTimeOffset CreatedAt,
    decimal? LatestGlobalScore);

public sealed record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int Total);

public sealed class CreateLandUnitRequestValidator : AbstractValidator<CreateLandUnitRequest>
{
    public CreateLandUnitRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Le nom de l'assiette est obligatoire.")
            .MaximumLength(160).WithMessage("Le nom ne peut pas dépasser 160 caractères.");

        RuleFor(x => x.ParcelIds)
            .NotNull().Must(ids => ids is { Count: > 0 })
            .WithMessage("Au moins une parcelle est requise.");

        RuleFor(x => x.ParcelIds)
            .Must(ids => ids is null || ids.All(id => id != Guid.Empty))
            .WithMessage("Les identifiants de parcelle doivent être valides.");

        RuleFor(x => x.ParcelIds)
            .Must(ids => ids is null || ids.Distinct().Count() == ids.Count)
            .WithMessage("La sélection contient des parcelles en double.");
    }
}
