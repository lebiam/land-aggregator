using FluentValidation;
using LandAggregator.Application.Analysis;
using LandAggregator.Application.Feasibility;
using LandAggregator.Application.Geometry;
using LandAggregator.Application.LandUnits;
using LandAggregator.Application.Notes;
using LandAggregator.Application.Parcels;
using LandAggregator.Application.Scoring;
using LandAggregator.Domain.Feasibility;
using LandAggregator.Domain.Notes;
using LandAggregator.Domain.Scoring;
using Microsoft.Extensions.DependencyInjection;

namespace LandAggregator.Application;

public static class DependencyInjection
{
    /// <summary>Registers domain services, the geometry service, validators and use-case services.</summary>
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // Pure, stateless domain services.
        services.AddSingleton<OpportunityScoringService>();
        services.AddSingleton<FeasibilityService>();
        services.AddSingleton<IOpportunityNarrativeGenerator, DeterministicNarrativeGenerator>();
        services.AddSingleton<IGeometryService, NtsGeometryService>();

        // Validators.
        services.AddValidatorsFromAssemblyContaining<CreateLandUnitRequestValidator>();

        // Use-case services.
        services.AddScoped<LandUnitAnalysisProvider>();
        services.AddScoped<ParcelQueryService>();
        services.AddScoped<LandUnitService>();
        services.AddScoped<ScoringAppService>();
        services.AddScoped<FeasibilityAppService>();
        services.AddScoped<NoteAppService>();

        return services;
    }
}
