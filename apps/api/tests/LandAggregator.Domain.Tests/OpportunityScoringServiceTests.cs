using LandAggregator.Domain.Common;
using LandAggregator.Domain.Scoring;
using Xunit;

namespace LandAggregator.Domain.Tests;

public class OpportunityScoringServiceTests
{
    private readonly OpportunityScoringService _sut = new();

    [Fact]
    public void UrbanPlanningScore_SingleUaParcel_Is90()
    {
        var analysis = TestData.Analysis(TestData.Parcel("UA", 800));
        Assert.Equal(90m, _sut.ComputeUrbanPlanningScore(analysis));
    }

    [Fact]
    public void UrbanPlanningScore_MultipleDistinctZones_AppliesTenPointPenalty()
    {
        // Weighted average (90*1000 + 75*1000) / 2000 = 82.5, minus 10 penalty = 72.5
        var analysis = TestData.Analysis(
            TestData.Parcel("UA", 1000),
            TestData.Parcel("UB", 1000));

        Assert.Equal(72.5m, _sut.ComputeUrbanPlanningScore(analysis));
    }

    [Fact]
    public void UrbanPlanningScore_SameZoneTwice_NoPenalty()
    {
        var analysis = TestData.Analysis(
            TestData.Parcel("UB", 500),
            TestData.Parcel("UB", 700));

        Assert.Equal(75m, _sut.ComputeUrbanPlanningScore(analysis));
    }

    [Theory]
    [InlineData(1500, 90)]
    [InlineData(2000, 90)]
    [InlineData(1000, 75)]
    [InlineData(1200, 75)]
    [InlineData(600, 60)]
    [InlineData(900, 60)]
    [InlineData(599, 35)]
    [InlineData(300, 35)]
    public void GeometryScore_FollowsAreaThresholds(decimal area, decimal expected)
        => Assert.Equal(expected, _sut.ComputeGeometryScore(area));

    [Theory]
    [InlineData(1, 90)]
    [InlineData(2, 75)]
    [InlineData(3, 60)]
    [InlineData(4, 40)]
    [InlineData(7, 40)]
    public void ParcelAssemblyScore_FollowsParcelCount(int count, decimal expected)
        => Assert.Equal(expected, _sut.ComputeParcelAssemblyScore(count));

    [Theory]
    [InlineData(1500, 90)]
    [InlineData(1800, 90)]
    [InlineData(1000, 75)]
    [InlineData(500, 60)]
    [InlineData(750, 60)]
    [InlineData(499, 35)]
    public void FinancialPotentialScore_FollowsFloorAreaThresholds(decimal floorArea, decimal expected)
        => Assert.Equal(expected, _sut.ComputeFinancialPotentialScore(floorArea));

    [Fact]
    public void GlobalScore_SingleUaParcel1500_Is84()
    {
        // urban=90, geometry=90, assembly=90, floor=1800 -> financial=90, location=60, risk=60
        // 90*.3 + 90*.2 + 90*.15 + 90*.15 + 60*.1 + 60*.1 = 84.0
        var analysis = TestData.Analysis(TestData.Parcel("UA", 1500));
        var result = _sut.Compute(analysis);

        Assert.Equal(84.0m, result.GlobalScore);
        Assert.Equal(90m, result.UrbanPlanningScore);
        Assert.Equal(90m, result.GeometryScore);
        Assert.Equal(90m, result.ParcelAssemblyScore);
        Assert.Equal(90m, result.FinancialPotentialScore);
        Assert.Equal(60m, result.LocationScore);
        Assert.Equal(60m, result.RiskScore);
        Assert.Equal(CalculationVersions.Score, result.CalculationVersion);
    }

    [Fact]
    public void Compute_ProducesDeterministicExplanationWithKeyElements()
    {
        var analysis = TestData.Analysis(
            TestData.Parcel("UA", 1000),
            TestData.Parcel("UA", 600));
        var result = _sut.Compute(analysis);

        Assert.Contains("Score global", result.Explanation);
        Assert.Contains("Points positifs", result.Explanation);
        Assert.Contains(CalculationVersions.Score, result.Explanation);
        Assert.Contains("pré-analyse indicative", result.Explanation);
        // Two location/risk warnings + general disclaimer
        Assert.Equal(3, result.Warnings.Count);
    }

    [Fact]
    public void Compute_IsDeterministic_SameInputsSameGlobalScore()
    {
        var a1 = TestData.Analysis(TestData.Parcel("UB", 900), TestData.Parcel("UB", 900));
        var a2 = TestData.Analysis(TestData.Parcel("UB", 900), TestData.Parcel("UB", 900));
        Assert.Equal(_sut.Compute(a1).GlobalScore, _sut.Compute(a2).GlobalScore);
    }

    [Fact]
    public void Compute_WithoutParcels_Throws()
    {
        var analysis = TestData.Analysis(0m);
        Assert.Throws<DomainException>(() => _sut.Compute(analysis));
    }
}
