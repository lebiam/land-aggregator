using LandAggregator.Domain.Common;
using LandAggregator.Domain.DataSets;
using LandAggregator.Domain.Feasibility;
using LandAggregator.Domain.LandUnits;
using LandAggregator.Domain.Notes;
using LandAggregator.Domain.Parcels;
using LandAggregator.Domain.Scoring;
using LandAggregator.Domain.Zoning;
using Microsoft.EntityFrameworkCore;

namespace LandAggregator.Infrastructure.Persistence;

public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Parcel> Parcels => Set<Parcel>();
    public DbSet<ParcelRelation> ParcelRelations => Set<ParcelRelation>();
    public DbSet<LandUnit> LandUnits => Set<LandUnit>();
    public DbSet<LandUnitParcel> LandUnitParcels => Set<LandUnitParcel>();
    public DbSet<ZoningProfile> ZoningProfiles => Set<ZoningProfile>();
    public DbSet<FeasibilityScenario> FeasibilityScenarios => Set<FeasibilityScenario>();
    public DbSet<OpportunityScore> OpportunityScores => Set<OpportunityScore>();
    public DbSet<OpportunityNote> OpportunityNotes => Set<OpportunityNote>();
    public DbSet<DataSetVersion> DataSetVersions => Set<DataSetVersion>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.HasPostgresExtension("postgis");

        b.Entity<Parcel>(e =>
        {
            e.ToTable("parcels");
            e.HasKey(x => x.Id);
            e.Property(x => x.CadastralReference).HasMaxLength(64).IsRequired();
            e.Property(x => x.CityCode).HasMaxLength(16).IsRequired();
            e.Property(x => x.CityName).HasMaxLength(128).IsRequired();
            e.Property(x => x.Section).HasMaxLength(16);
            e.Property(x => x.Number).HasMaxLength(16);
            e.Property(x => x.Address).HasMaxLength(256);
            e.Property(x => x.AreaSquareMeters).HasPrecision(18, 2);
            e.Property(x => x.CurrentBuildingFootprintSquareMeters).HasPrecision(18, 2);
            e.Property(x => x.ZoneCode).HasMaxLength(32);
            e.Property(x => x.Geometry).HasColumnType($"geometry(MultiPolygon, {Crs.Lambert93})").IsRequired();
            e.HasIndex(x => x.CadastralReference).IsUnique();
            e.HasIndex(x => x.ZoneCode);
            e.HasIndex(x => x.CityCode);
            e.HasIndex(x => x.Geometry).HasMethod("GIST");
        });

        b.Entity<ParcelRelation>(e =>
        {
            e.ToTable("parcel_relations");
            e.HasKey(x => x.Id);
            e.Property(x => x.RelationType).HasConversion<string>().HasMaxLength(32);
            e.Property(x => x.SharedBoundaryMeters).HasPrecision(18, 2);
            e.Property(x => x.DistanceMeters).HasPrecision(18, 2);
            e.HasIndex(x => new { x.SourceParcelId, x.TargetParcelId, x.RelationType }).IsUnique();
            e.HasIndex(x => x.TargetParcelId);
        });

        b.Entity<LandUnit>(e =>
        {
            e.ToTable("land_units");
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).HasMaxLength(160).IsRequired();
            e.Property(x => x.Status).HasConversion<string>().HasMaxLength(32);
            e.Property(x => x.TotalAreaSquareMeters).HasPrecision(18, 2);
            e.Property(x => x.CreatedBy).HasMaxLength(64);
            e.Property(x => x.Geometry).HasColumnType($"geometry(MultiPolygon, {Crs.Lambert93})").IsRequired();
            e.HasMany(x => x.Parcels).WithOne().HasForeignKey(p => p.LandUnitId).OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(x => x.Status);
        });

        b.Entity<LandUnitParcel>(e =>
        {
            e.ToTable("land_unit_parcels");
            e.HasKey(x => new { x.LandUnitId, x.ParcelId });
            e.HasIndex(x => x.ParcelId);
        });

        b.Entity<ZoningProfile>(e =>
        {
            e.ToTable("zoning_profiles");
            e.HasKey(x => x.Id);
            e.Property(x => x.ZoneCode).HasMaxLength(32).IsRequired();
            e.Property(x => x.DisplayName).HasMaxLength(128);
            e.Property(x => x.BuildableFloorAreaCoefficient).HasPrecision(6, 4);
            e.Property(x => x.RulesVersion).HasMaxLength(32);
            e.Property(x => x.Disclaimer).HasMaxLength(512);
            e.HasIndex(x => x.ZoneCode).IsUnique();
        });

        b.Entity<FeasibilityScenario>(e =>
        {
            e.ToTable("feasibility_scenarios");
            e.HasKey(x => x.Id);
            e.Property(x => x.EstimatedBuildableFloorAreaSquareMeters).HasPrecision(18, 2);
            e.Property(x => x.RiskLevel).HasConversion<string>().HasMaxLength(16);
            e.Property(x => x.AssumptionsJson).HasColumnType("jsonb");
            e.Property(x => x.CalculationVersion).HasMaxLength(32);
            e.HasIndex(x => new { x.LandUnitId, x.CreatedAt });
        });

        b.Entity<OpportunityScore>(e =>
        {
            e.ToTable("opportunity_scores");
            e.HasKey(x => x.Id);
            e.Property(x => x.GlobalScore).HasPrecision(6, 2);
            e.Property(x => x.UrbanPlanningScore).HasPrecision(6, 2);
            e.Property(x => x.GeometryScore).HasPrecision(6, 2);
            e.Property(x => x.LocationScore).HasPrecision(6, 2);
            e.Property(x => x.ParcelAssemblyScore).HasPrecision(6, 2);
            e.Property(x => x.FinancialPotentialScore).HasPrecision(6, 2);
            e.Property(x => x.RiskScore).HasPrecision(6, 2);
            e.Property(x => x.CalculationVersion).HasMaxLength(32);
            e.Property(x => x.InputsSnapshotJson).HasColumnType("jsonb");
            e.HasIndex(x => new { x.LandUnitId, x.CreatedAt });
        });

        b.Entity<OpportunityNote>(e =>
        {
            e.ToTable("opportunity_notes");
            e.HasKey(x => x.Id);
            e.Property(x => x.Title).HasMaxLength(256);
            e.Property(x => x.Recommendation).HasMaxLength(128);
            e.Property(x => x.GeneratorVersion).HasMaxLength(64);
            e.Property(x => x.StrengthsJson).HasColumnType("jsonb");
            e.Property(x => x.WeaknessesJson).HasColumnType("jsonb");
            e.Property(x => x.RisksJson).HasColumnType("jsonb");
            e.Property(x => x.AssumptionsJson).HasColumnType("jsonb");
            e.Property(x => x.DataProvenanceJson).HasColumnType("jsonb");
            e.HasIndex(x => new { x.LandUnitId, x.GeneratedAt });
        });

        b.Entity<DataSetVersion>(e =>
        {
            e.ToTable("dataset_versions");
            e.HasKey(x => x.Id);
            e.Property(x => x.SourceName).HasMaxLength(128).IsRequired();
            e.Property(x => x.SourceVersion).HasMaxLength(64).IsRequired();
            e.Property(x => x.Status).HasConversion<string>().HasMaxLength(16);
            e.Property(x => x.Checksum).HasMaxLength(128);
            e.Property(x => x.Notes).HasMaxLength(512);
        });
    }
}
