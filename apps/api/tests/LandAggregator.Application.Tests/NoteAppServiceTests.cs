using LandAggregator.Application.Analysis;
using LandAggregator.Application.Geometry;
using LandAggregator.Application.LandUnits;
using LandAggregator.Application.Notes;
using LandAggregator.Domain.DataSets;
using LandAggregator.Domain.Feasibility;
using LandAggregator.Domain.Notes;
using LandAggregator.Domain.Parcels;
using LandAggregator.Domain.Scoring;
using NetTopologySuite.Geometries;
using Xunit;

namespace LandAggregator.Application.Tests;

public class NoteAppServiceTests
{
    [Fact]
    public async Task GenerateAsync_ProducesNote_AndPersistsScoreAndFeasibility()
    {
        // Shared fakes so the created LandUnit is visible to the note service.
        var dataSet = new DataSetVersion { SourceName = "Démo", SourceVersion = "seed-v0", Status = DataSetVersionStatus.Published };

        var a = MakeParcel(GeometryTestData.Rectangle(650_000, 6_860_000, 30, 50), "A-1", 1500, "UA", dataSet.Id);
        var b = MakeParcel(GeometryTestData.Rectangle(650_030, 6_860_000, 30, 50), "B-1", 1500, "UA", dataSet.Id);

        var parcelRepo = new FakeParcelRepository(new[] { a, b });
        var landUnitRepo = new FakeLandUnitRepository();
        var scoreRepo = new FakeScoreRepository();
        var feasRepo = new FakeFeasibilityRepository();
        var noteRepo = new FakeNoteRepository();
        var zoningRepo = new FakeZoningRepository();
        var dataSetRepo = new FakeDataSetVersionRepository(dataSet);
        var uow = new FakeUnitOfWork();
        var geometry = new NtsGeometryService();

        var landUnitService = new LandUnitService(
            new CreateLandUnitRequestValidator(), parcelRepo, landUnitRepo, scoreRepo, feasRepo, noteRepo, geometry, uow);

        var unit = await landUnitService.CreateAsync(
            new CreateLandUnitRequest("Assiette démo", new[] { a.Id, b.Id }), CancellationToken.None);

        var analysisProvider = new LandUnitAnalysisProvider(landUnitRepo, parcelRepo, zoningRepo);
        var noteService = new NoteAppService(
            analysisProvider, new OpportunityScoringService(), new FeasibilityService(),
            new DeterministicNarrativeGenerator(), scoreRepo, feasRepo, noteRepo, dataSetRepo, uow);

        var note = await noteService.GenerateAsync(unit.Id, CancellationToken.None);

        Assert.Contains("Note d'opportunité", note.Title);
        Assert.NotEmpty(note.Strengths);
        Assert.NotEmpty(note.Risks);
        Assert.False(string.IsNullOrWhiteSpace(note.Recommendation));
        Assert.NotNull(note.Provenance);
        Assert.Equal("Démo", note.Provenance!.SourceName);

        // A latest score and feasibility were persisted for traceability.
        Assert.NotEmpty(scoreRepo.Store);
        Assert.NotEmpty(feasRepo.Store);
    }

    private static Parcel MakeParcel(MultiPolygon g, string reference, decimal area, string zone, Guid dataSetId)
        => new()
        {
            CadastralReference = reference,
            CityCode = "00000",
            CityName = "Quartier Démonstration",
            Section = "AA",
            Number = reference,
            AreaSquareMeters = area,
            Geometry = g,
            ZoneCode = zone,
            DataSetVersionId = dataSetId
        };
}
