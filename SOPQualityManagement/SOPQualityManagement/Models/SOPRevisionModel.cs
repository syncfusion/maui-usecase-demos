using System.Text.Json.Serialization;

namespace SOPQualityManagement.Models;

/// <summary>A stored snapshot of an SOP at a workflow step. Snapshots are never changed after they are added.</summary>
public sealed class SOPRevisionModel
{
    public string Version { get; set; } = "1.0";
    public SOPStatus Status { get; set; }
    public string ContentHtml { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public DateTime CreatedOn { get; set; }
    public string Note { get; set; } = string.Empty;

    [JsonIgnore] public string VersionLabel => $"v{Version}";
}
