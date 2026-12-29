using System.Text.Json.Serialization;

namespace SOPQualityManagement.Models;

/// <summary>A review comment or decision recorded on an SOP.</summary>
public sealed class ReviewCommentModel
{
    public string Id { get; set; } = string.Empty;
    public string SopId { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public string Reviewer { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public ReviewKind Kind { get; set; }
    public DateTime CreatedOn { get; set; }

    [JsonIgnore] public string DateLabel => CreatedOn.ToLocalTime().ToString("yyyy-MM-dd HH:mm");
    [JsonIgnore] public string VersionLabel => $"v{Version}";
    [JsonIgnore] public string KindLabel => Kind switch
    {
        ReviewKind.ChangesRequested => "Changes Requested",
        ReviewKind.Approved => "Approved",
        _ => "Comment"
    };
}
