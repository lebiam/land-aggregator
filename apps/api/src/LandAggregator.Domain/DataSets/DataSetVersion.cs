namespace LandAggregator.Domain.DataSets;

public enum DataSetVersionStatus
{
    Imported,
    Published,
    Archived,
    Failed
}

/// <summary>Traceability record for an imported batch of data (provenance).</summary>
public class DataSetVersion
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string SourceName { get; set; } = string.Empty;
    public string SourceVersion { get; set; } = string.Empty;
    public DateTimeOffset ImportedAt { get; set; } = DateTimeOffset.UtcNow;
    public DataSetVersionStatus Status { get; set; } = DataSetVersionStatus.Imported;
    public int RecordCount { get; set; }
    public string? Checksum { get; set; }
    public string? Notes { get; set; }
}
