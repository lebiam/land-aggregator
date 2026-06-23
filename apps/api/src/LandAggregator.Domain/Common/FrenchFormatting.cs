using System.Globalization;

namespace LandAggregator.Domain.Common;

/// <summary>
/// French number formatting that does not depend on an installed culture, so it works under
/// <c>InvariantGlobalization</c>. Group separator = narrow no-break space, decimal = comma.
/// </summary>
public static class FrenchFormatting
{
    public static readonly NumberFormatInfo Numbers = new()
    {
        NumberGroupSeparator = " ",
        NumberDecimalSeparator = ",",
        NumberGroupSizes = [3]
    };
}
