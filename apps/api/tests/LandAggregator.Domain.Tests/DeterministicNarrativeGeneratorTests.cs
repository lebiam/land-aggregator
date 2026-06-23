using LandAggregator.Domain.Common;
using LandAggregator.Domain.Feasibility;
using LandAggregator.Domain.Notes;
using LandAggregator.Domain.Scoring;
using Xunit;

namespace LandAggregator.Domain.Tests;

public class DeterministicNarrativeGeneratorTests
{
    private readonly OpportunityScoringService _scoring = new();
    private readonly FeasibilityService _feasibility = new();
    private readonly DeterministicNarrativeGenerator _sut = new();

    [Theory]
    [InlineData(75, "À approfondir")]
    [InlineData(90, "À approfondir")]
    [InlineData(55, "À qualifier")]
    [InlineData(74.9, "À qualifier")]
    [InlineData(54.9, "À écarter ou à investiguer avec prudence")]
    [InlineData(30, "À écarter ou à investiguer avec prudence")]
    public void ResolveRecommendation_FollowsThresholds(decimal score, string expected)
        => Assert.Equal(expected, DeterministicNarrativeGenerator.ResolveRecommendation(score));

    [Fact]
    public void Generate_ProducesStructuredNoteWithAllSections()
    {
        var content = GenerateFor(TestData.Parcel("UA", 1500));

        Assert.Contains("Note d'opportunité", content.Title);
        Assert.False(string.IsNullOrWhiteSpace(content.Summary));
        Assert.NotEmpty(content.Strengths);
        Assert.NotEmpty(content.Risks);
        Assert.NotEmpty(content.Assumptions);
        Assert.Equal("À approfondir", content.Recommendation); // global 84 >= 75
        Assert.Equal(CalculationVersions.NarrativeGenerator, content.GeneratorVersion);
        Assert.Equal("Démo", content.Provenance.SourceName);
    }

    [Fact]
    public void Generate_IsDeterministic_ExceptForTimestamps()
    {
        var c1 = GenerateFor(TestData.Parcel("UB", 700));
        var c2 = GenerateFor(TestData.Parcel("UB", 700));

        Assert.Equal(c1.Title, c2.Title);
        Assert.Equal(c1.Summary, c2.Summary);
        Assert.Equal(c1.Recommendation, c2.Recommendation);
        Assert.Equal(c1.Strengths, c2.Strengths);
        Assert.Equal(c1.Weaknesses, c2.Weaknesses);
    }

    private NoteContent GenerateFor(params Analysis.ParcelAnalysisInput[] parcels)
    {
        var analysis = TestData.Analysis(parcels);
        var score = _scoring.Compute(analysis);
        var feasibility = _feasibility.Compute(analysis, score.GlobalScore);
        var context = new NoteGenerationContext(
            LandUnitId: Guid.NewGuid(),
            LandUnitName: "Assiette test",
            Localisation: "Quartier Démonstration",
            CadastralReferences: parcels.Select(p => p.CadastralReference).ToList(),
            TotalAreaSquareMeters: analysis.TotalAreaSquareMeters,
            DominantZoneCode: analysis.DominantZoneCode,
            Score: score,
            Feasibility: feasibility,
            Provenance: new NoteDataProvenance("Démo", "seed-v0", DateTimeOffset.UtcNow));

        return _sut.Generate(context);
    }
}
