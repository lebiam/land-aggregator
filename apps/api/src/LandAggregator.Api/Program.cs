using LandAggregator.Api.Infrastructure;
using LandAggregator.Application;
using LandAggregator.Infrastructure;
using LandAggregator.Infrastructure.Persistence;
using LandAggregator.Infrastructure.Seeding;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite.IO.Converters;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Postgres")
    ?? Environment.GetEnvironmentVariable("CONNECTION_STRING")
    ?? "Host=localhost;Port=5433;Database=land_aggregator;Username=land;Password=land";

builder.Services.AddInfrastructure(connectionString);
builder.Services.AddApplicationServices();

builder.Services
    .AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new GeoJsonConverterFactory()));

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ProblemDetailsExceptionHandler>();
builder.Services.AddOpenApi();

var corsOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?? new[] { "http://localhost:4200" };
builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
    policy.WithOrigins(corsOrigins).AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

// CLI commands for the dev scripts: `dotnet run -- migrate` / `dotnet run -- seed`.
if (args.Length > 0 && args[0] is "migrate" or "seed")
{
    await RunDataCommandAsync(app, args[0]);
    return;
}

app.UseExceptionHandler();
app.UseMiddleware<CorrelationIdMiddleware>();
app.UseCors();

app.MapOpenApi();
app.MapControllers();
app.MapHealthChecks("/health");

app.Run();

static async Task RunDataCommandAsync(WebApplication app, string command)
{
    using var scope = app.Services.CreateScope();
    var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DataCommand");
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    logger.LogInformation("Application des migrations…");
    await db.Database.MigrateAsync();

    if (command == "seed")
    {
        logger.LogInformation("Seed des données de démonstration…");
        var seeder = scope.ServiceProvider.GetRequiredService<DatabaseSeeder>();
        await seeder.SeedAsync(CancellationToken.None);
    }

    logger.LogInformation("Commande '{Command}' terminée.", command);
}

/// <summary>Exposed for integration tests (WebApplicationFactory).</summary>
public partial class Program { }
