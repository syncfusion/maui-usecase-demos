using System.Text.Json.Serialization;

namespace SOPQualityManagement.Models;

/// <summary>SOP metadata, content (HTML) and its revision snapshots.</summary>
public sealed class SOPModel
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string SopType { get; set; } = string.Empty;
    public string Owner { get; set; } = string.Empty;
    public string Version { get; set; } = "1.0";
    public SOPStatus Status { get; set; } = SOPStatus.Draft;
    public string ContentHtml { get; set; } = string.Empty;
    public string? SourceFileName { get; set; }
    public string? TemplateId { get; set; }
    public string? Reviewer { get; set; }
    public DateTime? ReviewAssignedOn { get; set; }
    public string? ApprovedBy { get; set; }
    public DateTime? ApprovedOn { get; set; }
    public PublicationRecord? Publication { get; set; }
    public DateTime CreatedOn { get; set; }
    public DateTime LastUpdated { get; set; }
    public List<SOPRevisionModel> Revisions { get; set; } = [];

    [JsonIgnore] public string VersionLabel => $"v{Version}";
    [JsonIgnore] public string StatusLabel => Status.ToDisplay();
    [JsonIgnore] public string LastUpdatedLabel => LastUpdated.ToLocalTime().ToString("yyyy-MM-dd");
    [JsonIgnore] public string DisplayName => $"{Id} · {Title}";
}
