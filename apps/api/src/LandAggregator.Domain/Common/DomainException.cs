namespace LandAggregator.Domain.Common;

/// <summary>Base type for business-rule violations raised by the domain.</summary>
public class DomainException : Exception
{
    public DomainException(string message) : base(message) { }
}
