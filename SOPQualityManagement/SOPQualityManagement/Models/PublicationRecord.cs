namespace SOPQualityManagement.Models;

/// <summary>Signature and publication details saved when an SOP is published (demonstration only).</summary>
public sealed class PublicationRecord
{
    public string Approver { get; set; } = string.Empty;
    public DateTime EffectiveDate { get; set; }
    public DateTime PublishedOn { get; set; }
    public string SignatureStrokes { get; set; } = string.Empty;
}
