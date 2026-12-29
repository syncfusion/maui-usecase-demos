using System.ComponentModel.DataAnnotations;
using CommunityToolkit.Mvvm.ComponentModel;

namespace SOPQualityManagement.ViewModels;

/// <summary>The Document Metadata form on Upload SOP, edited in an SfDataForm.</summary>
public sealed partial class SOPMetadata : ObservableObject
{
    [ObservableProperty]
    [property: Required(ErrorMessage = "Enter the SOP title.")]
    [property: Display(Name = "SOP Title", Prompt = "e.g. CNC Spindle Calibration & Lockout Procedure", Order = 0)]
    private string? _title;

    [ObservableProperty]
    [property: Required(ErrorMessage = "Select a department.")]
    [property: Display(Name = "Department", Prompt = "Select a department", Order = 1)]
    private string? _department;

    [ObservableProperty]
    [property: Required(ErrorMessage = "Select the document owner.")]
    [property: Display(Name = "Document Owner", Prompt = "Select the document owner", Order = 2)]
    private string? _owner;

    [ObservableProperty]
    [property: Required(ErrorMessage = "Select the SOP type.")]
    [property: Display(Name = "SOP Type", Prompt = "Select the SOP type", Order = 3)]
    private string? _sopType;

    [Display(AutoGenerateField = false)]
    public bool IsValid =>
        !string.IsNullOrWhiteSpace(Title) && !string.IsNullOrWhiteSpace(Department)
        && !string.IsNullOrWhiteSpace(Owner) && !string.IsNullOrWhiteSpace(SopType);

    public void Clear()
    {
        Title = Department = Owner = SopType = null;
    }
}
