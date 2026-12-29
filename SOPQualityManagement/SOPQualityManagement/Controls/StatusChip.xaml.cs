using SOPQualityManagement.Models;

namespace SOPQualityManagement.Controls;

/// <summary>A colored chip for an SOP status, with the same colors on every screen.</summary>
public partial class StatusChip : ContentView
{
    public static readonly BindableProperty StatusProperty = BindableProperty.Create(
        nameof(Status), typeof(SOPStatus), typeof(StatusChip), SOPStatus.Draft,
        propertyChanged: (b, _, _) => ((StatusChip)b).OnPropertyChanged(nameof(Text)));

    public StatusChip()
    {
        InitializeComponent();
    }

    public SOPStatus Status
    {
        get => (SOPStatus)GetValue(StatusProperty);
        set => SetValue(StatusProperty, value);
    }

    public string Text => Status.ToDisplay();
}
