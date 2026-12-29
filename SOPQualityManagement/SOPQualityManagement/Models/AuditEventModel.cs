using System.Text.Json.Serialization;

namespace SOPQualityManagement.Models;

/// <summary>One entry of an SOP's audit timeline.</summary>
public sealed class AuditEventModel
{
    public string Id { get; set; } = string.Empty;
    public string SopId { get; set; } = string.Empty;
    public AuditEventType Type { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string PerformedBy { get; set; } = string.Empty;
    public DateTime OccurredOn { get; set; }
    public SOPStatus Status { get; set; }

    [JsonIgnore] public string VersionLabel => $"v{Version}";
    [JsonIgnore] public string DateLabel => OccurredOn.ToLocalTime().ToString("yyyy-MM-dd HH:mm");
}
