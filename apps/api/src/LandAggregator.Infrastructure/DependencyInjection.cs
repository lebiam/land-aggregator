using LandAggregator.Application.Abstractions;
using LandAggregator.Infrastructure.Persistence;
using LandAggregator.Infrastructure.Seeding;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace LandAggregator.Infrastructure;

public static class DependencyInjection
{
    /// <summary>Registers the PostGIS-backed persistence, repositories, unit of work and seeder.</summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(connectionString, npgsql =>
            {
                npgsql.UseNetTopologySuite();
                npgsql.MigrationsAssembly(typeof(AppDbContext).Assembly.GetName().Name);
            }));

        services.AddScoped<IParcelRepository, EfParcelRepository>();
        services.AddScoped<IZoningRepository, EfZoningRepository>();
        services.AddScoped<ILandUnitRepository, EfLandUnitRepository>();
        services.AddScoped<IOpportunityScoreRepository, EfOpportunityScoreRepository>();
        services.AddScoped<IFeasibilityScenarioRepository, EfFeasibilityScenarioRepository>();
        services.AddScoped<IOpportunityNoteRepository, EfOpportunityNoteRepository>();
        services.AddScoped<IDataSetVersionRepository, EfDataSetVersionRepository>();
        services.AddScoped<IUnitOfWork, EfUnitOfWork>();
        services.AddScoped<DatabaseSeeder>();

        services.AddHealthChecks().AddDbContextCheck<AppDbContext>("postgres");

        return services;
    }
}
