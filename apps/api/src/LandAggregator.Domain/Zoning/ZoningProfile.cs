using LandAggregator.Domain.Common;

namespace LandAggregator.Domain.Zoning;

/// <summary>
/// Simplified V0 zoning rule. The coefficients are illustrative only and do not
/// represent any legal computation of constructibility (see <see cref="Disclaimers.Zoning"/>).
/// </summary>
public class ZoningProfile
{
    /// <summary>Conventional code used when a parcel has no known zone.</summary>
    public const string UnknownZoneCode = "UNKNOWN";

    public Guid Id { get; set; } = Guid.NewGuid();
    public string ZoneCode { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public int UrbanPlanningScore { get; set; }
    public decimal BuildableFloorAreaCoefficient { get; set; }
    public bool IsFavorable { get; set; }
    public string RulesVersion { get; set; } = "zoning-v0.1.0";
    public string Disclaimer { get; set; } = Disclaimers.Zoning;
}
