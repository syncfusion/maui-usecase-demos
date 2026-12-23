namespace SOPQualityManagement.Models;

/// <summary>Everything the app keeps on disk, as loaded by LocalDataService.</summary>
public sealed class SOPData
{
    public int SchemaVersion { get; set; } = 1;
    public List<SOPModel> Sops { get; set; } = [];
    public ReferenceData Reference { get; set; } = new();
    public List<ReviewCommentModel> Reviews { get; set; } = [];
    public List<AuditEventModel> Events { get; set; } = [];
}

/// <summary>The content of sops.json.</summary>
public sealed class SopsFile
{
    public int SchemaVersion { get; set; } = 1;
    public List<SOPModel> Sops { get; set; } = [];
}
