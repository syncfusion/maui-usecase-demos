using CommunityToolkit.Mvvm.ComponentModel;
using System.Text.Json.Serialization;

namespace SOPQualityManagement.Models;

/// <summary>A predefined SOP template from sop-templates.json.</summary>
public sealed partial class SOPTemplateModel : ObservableObject
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string SopType { get; set; } = string.Empty;
    public string ContentHtml { get; set; } = string.Empty;

    [ObservableProperty]
    [property: JsonIgnore]
    private bool _isSelected;
}

public sealed class SampleUser
{
    public string Name { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public bool IsDefaultReviewer { get; set; }

    [JsonIgnore] public string DisplayName => $"{Name} ({Title})";
}

/// <summary>The content of sop-templates.json: templates and the reference lists.</summary>
public sealed class ReferenceData
{
    public List<SOPTemplateModel> Templates { get; set; } = [];
    public List<string> Departments { get; set; } = [];
    public List<string> SopTypes { get; set; } = [];
    public List<SampleUser> Users { get; set; } = [];
}
