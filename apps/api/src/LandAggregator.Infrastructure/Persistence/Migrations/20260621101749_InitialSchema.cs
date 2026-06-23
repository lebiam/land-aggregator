using System;
using Microsoft.EntityFrameworkCore.Migrations;
using NetTopologySuite.Geometries;

#nullable disable

namespace LandAggregator.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class InitialSchema : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterDatabase()
            .Annotation("Npgsql:PostgresExtension:postgis", ",,");

        migrationBuilder.CreateTable(
            name: "dataset_versions",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                SourceName = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                SourceVersion = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                ImportedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Status = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                RecordCount = table.Column<int>(type: "integer", nullable: false),
                Checksum = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                Notes = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_dataset_versions", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "feasibility_scenarios",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                LandUnitId = table.Column<Guid>(type: "uuid", nullable: false),
                EstimatedBuildableFloorAreaSquareMeters = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                EstimatedHousingCount = table.Column<int>(type: "integer", nullable: false),
                EstimatedParkingCount = table.Column<int>(type: "integer", nullable: false),
                RiskLevel = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                AssumptionsJson = table.Column<string>(type: "jsonb", nullable: false),
                CalculationVersion = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_feasibility_scenarios", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "land_units",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                Status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                Geometry = table.Column<MultiPolygon>(type: "geometry(MultiPolygon, 2154)", nullable: false),
                TotalAreaSquareMeters = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                ParcelCount = table.Column<int>(type: "integer", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                CreatedBy = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_land_units", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "opportunity_notes",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                LandUnitId = table.Column<Guid>(type: "uuid", nullable: false),
                Title = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                Summary = table.Column<string>(type: "text", nullable: false),
                StrengthsJson = table.Column<string>(type: "jsonb", nullable: false),
                WeaknessesJson = table.Column<string>(type: "jsonb", nullable: false),
                RisksJson = table.Column<string>(type: "jsonb", nullable: false),
                AssumptionsJson = table.Column<string>(type: "jsonb", nullable: false),
                DataProvenanceJson = table.Column<string>(type: "jsonb", nullable: false),
                Recommendation = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                GeneratedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                GeneratorVersion = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_opportunity_notes", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "opportunity_scores",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                LandUnitId = table.Column<Guid>(type: "uuid", nullable: false),
                GlobalScore = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: false),
                UrbanPlanningScore = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: false),
                GeometryScore = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: false),
                LocationScore = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: false),
                ParcelAssemblyScore = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: false),
                FinancialPotentialScore = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: false),
                RiskScore = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: false),
                Explanation = table.Column<string>(type: "text", nullable: false),
                CalculationVersion = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                InputsSnapshotJson = table.Column<string>(type: "jsonb", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_opportunity_scores", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "parcel_relations",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                SourceParcelId = table.Column<Guid>(type: "uuid", nullable: false),
                TargetParcelId = table.Column<Guid>(type: "uuid", nullable: false),
                RelationType = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                SharedBoundaryMeters = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                DistanceMeters = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                ComputedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                DataSetVersionId = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_parcel_relations", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "parcels",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                CadastralReference = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                CityCode = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                CityName = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                Section = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                Number = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                Address = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                AreaSquareMeters = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                Geometry = table.Column<MultiPolygon>(type: "geometry(MultiPolygon, 2154)", nullable: false),
                ZoneCode = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                CurrentBuildingFootprintSquareMeters = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                DataSetVersionId = table.Column<Guid>(type: "uuid", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_parcels", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "zoning_profiles",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                ZoneCode = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                DisplayName = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                UrbanPlanningScore = table.Column<int>(type: "integer", nullable: false),
                BuildableFloorAreaCoefficient = table.Column<decimal>(type: "numeric(6,4)", precision: 6, scale: 4, nullable: false),
                IsFavorable = table.Column<bool>(type: "boolean", nullable: false),
                RulesVersion = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                Disclaimer = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_zoning_profiles", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "land_unit_parcels",
            columns: table => new
            {
                LandUnitId = table.Column<Guid>(type: "uuid", nullable: false),
                ParcelId = table.Column<Guid>(type: "uuid", nullable: false),
                AddedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_land_unit_parcels", x => new { x.LandUnitId, x.ParcelId });
                table.ForeignKey(
                    name: "FK_land_unit_parcels_land_units_LandUnitId",
                    column: x => x.LandUnitId,
                    principalTable: "land_units",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_feasibility_scenarios_LandUnitId_CreatedAt",
            table: "feasibility_scenarios",
            columns: new[] { "LandUnitId", "CreatedAt" });

        migrationBuilder.CreateIndex(
            name: "IX_land_unit_parcels_ParcelId",
            table: "land_unit_parcels",
            column: "ParcelId");

        migrationBuilder.CreateIndex(
            name: "IX_land_units_Status",
            table: "land_units",
            column: "Status");

        migrationBuilder.CreateIndex(
            name: "IX_opportunity_notes_LandUnitId_GeneratedAt",
            table: "opportunity_notes",
            columns: new[] { "LandUnitId", "GeneratedAt" });

        migrationBuilder.CreateIndex(
            name: "IX_opportunity_scores_LandUnitId_CreatedAt",
            table: "opportunity_scores",
            columns: new[] { "LandUnitId", "CreatedAt" });

        migrationBuilder.CreateIndex(
            name: "IX_parcel_relations_SourceParcelId_TargetParcelId_RelationType",
            table: "parcel_relations",
            columns: new[] { "SourceParcelId", "TargetParcelId", "RelationType" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_parcel_relations_TargetParcelId",
            table: "parcel_relations",
            column: "TargetParcelId");

        migrationBuilder.CreateIndex(
            name: "IX_parcels_CadastralReference",
            table: "parcels",
            column: "CadastralReference",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_parcels_CityCode",
            table: "parcels",
            column: "CityCode");

        migrationBuilder.CreateIndex(
            name: "IX_parcels_Geometry",
            table: "parcels",
            column: "Geometry")
            .Annotation("Npgsql:IndexMethod", "GIST");

        migrationBuilder.CreateIndex(
            name: "IX_parcels_ZoneCode",
            table: "parcels",
            column: "ZoneCode");

        migrationBuilder.CreateIndex(
            name: "IX_zoning_profiles_ZoneCode",
            table: "zoning_profiles",
            column: "ZoneCode",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "dataset_versions");

        migrationBuilder.DropTable(
            name: "feasibility_scenarios");

        migrationBuilder.DropTable(
            name: "land_unit_parcels");

        migrationBuilder.DropTable(
            name: "opportunity_notes");

        migrationBuilder.DropTable(
            name: "opportunity_scores");

        migrationBuilder.DropTable(
            name: "parcel_relations");

        migrationBuilder.DropTable(
            name: "parcels");

        migrationBuilder.DropTable(
            name: "zoning_profiles");

        migrationBuilder.DropTable(
            name: "land_units");
    }
}
