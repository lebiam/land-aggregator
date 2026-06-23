using LandAggregator.Domain.Common;
using LandAggregator.Domain.Feasibility;
using Xunit;

namespace LandAggregator.Domain.Tests;

public class FeasibilityServiceTests
{
    private readonly FeasibilityService _sut = new();

    [Fact]
    public void Compute_Ua1000_FloorAreaHousingAndParking()
    {
        // 1000 * 1.20 = 1200 floor area; floor(1200/65)=18; ceil(18*1.2)=22
        var analysis = TestData.Analysis(TestData.Parcel("UA", 1000));
        var result = _sut.Compute(analysis, globalScore: 80m);

        Assert.Equal(1200m, result.EstimatedBuildableFloorAreaSquareMeters);
        Assert.Equal(18, result.EstimatedHousingCount);
        Assert.Equal(22, result.EstimatedParkingCount);
        Assert.Equal(CalculationVersions.Feasibility, result.CalculationVersion);
    }

    [Fact]
    public void Compute_Ub1000_FloorAreaHousingAndParking()
    {
        // 1000 * 0.90 = 900 floor area; floor(900/65)=13; ceil(13*1.2)=16
        var analysis = TestData.Analysis(TestData.Parcel("UB", 1000));
        var result = _sut.Compute(analysis, globalScore: 60m);

        Assert.Equal(900m, result.EstimatedBuildableFloorAreaSquareMeters);
        Assert.Equal(13, result.EstimatedHousingCount);
        Assert.Equal(16, result.EstimatedParkingCount);
    }

    [Fact]
    public void Compute_MultiZone_SumsFloorAreaPerParcel()
    {
        // UA 1000 -> 1200 ; UC 1000 -> 600 ; total 1800
        var analysis = TestData.Analysis(
            TestData.Parcel("UA", 1000),
            TestData.Parcel("UC", 1000));
        var result = _sut.Compute(analysis, globalScore: 70m);

        Assert.Equal(1800m, result.EstimatedBuildableFloorAreaSquareMeters);
        Assert.Equal(27, result.EstimatedHousingCount); // floor(1800/65)=27
        Assert.Equal(33, result.EstimatedParkingCount);  // ceil(27*1.2)=33
    }

    [Theory]
    [InlineData(75, RiskLevel.Low)]
    [InlineData(90, RiskLevel.Low)]
    [InlineData(74.9, RiskLevel.Medium)]
    [InlineData(55, RiskLevel.Medium)]
    [InlineData(54.9, RiskLevel.High)]
    [InlineData(40, RiskLevel.High)]
    public void ResolveRiskLevel_FollowsGlobalScoreThresholds(decimal score, RiskLevel expected)
        => Assert.Equal(expected, FeasibilityService.ResolveRiskLevel(score));

    [Fact]
    public void Compute_AssumptionsContainCoefficientsAndDisclaimer()
    {
        var analysis = TestData.Analysis(TestData.Parcel("UA", 800));
        var result = _sut.Compute(analysis, globalScore: 80m);

        Assert.Equal(65m, result.Assumptions.AverageHousingFloorAreaSquareMeters);
        Assert.Equal(1.2m, result.Assumptions.ParkingRatioPerHousing);
        Assert.True(result.Assumptions.ZoningCoefficients.ContainsKey("UA"));
        Assert.Equal(1.20m, result.Assumptions.ZoningCoefficients["UA"]);
        Assert.Contains("pré-estimation", result.Assumptions.Disclaimer);
        Assert.Single(result.Warnings);
    }

    [Fact]
    public void Compute_WithoutParcels_Throws()
        => Assert.Throws<DomainException>(() => _sut.Compute(TestData.Analysis(0m), 50m));
}
