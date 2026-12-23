using System.Collections.ObjectModel;
using Syncfusion.Maui.ProgressBar;

namespace SOPQualityManagement.Controls;

/// <summary>
/// The five-step workflow indicator (Upload → Editor → Review → Sign &amp; Publish → Audit Timeline).
/// The current page's step is active; the steps before it show as done.
/// </summary>
public partial class WorkflowStepper : ContentView
{
    private static readonly string[] WideLabels = ["Upload", "Editor", "Review", "Sign & Publish", "Audit Timeline"];
    private static readonly string[] CompactLabels = ["Upload", "Editor", "Review", "Sign", "Audit"];

    public static readonly BindableProperty ActiveStepProperty =
        BindableProperty.Create(nameof(ActiveStep), typeof(int), typeof(WorkflowStepper), 0);

    public static readonly BindableProperty IsCompactProperty =
        BindableProperty.Create(nameof(IsCompact), typeof(bool), typeof(WorkflowStepper), false,
            propertyChanged: (b, _, n) => ((WorkflowStepper)b).ApplyLayout((bool)n));

    public WorkflowStepper()
    {
        Steps = new ObservableCollection<StepProgressBarItem>(WideLabels.Select(l => new StepProgressBarItem { PrimaryText = l }));
        InitializeComponent();
    }

    public ObservableCollection<StepProgressBarItem> Steps { get; }

    /// <summary>0 Upload, 1 Editor, 2 Review, 3 Sign &amp; Publish, 4 Audit Timeline.</summary>
    public int ActiveStep
    {
        get => (int)GetValue(ActiveStepProperty);
        set => SetValue(ActiveStepProperty, value);
    }

    public bool IsCompact
    {
        get => (bool)GetValue(IsCompactProperty);
        set => SetValue(IsCompactProperty, value);
    }

    private void ApplyLayout(bool compact)
    {
        var labels = compact ? CompactLabels : WideLabels;
        for (var i = 0; i < Steps.Count; i++)
        {
            Steps[i].PrimaryText = labels[i];
        }
        StepBar.LabelPosition = compact ? LabelPosition.Bottom : LabelPosition.End;
        StepBar.StepSize = compact ? 20 : 24;
        // Bottom labels are centered under the step, so the outer labels need room at the edges.
        StepBar.Margin = compact ? new Thickness(12, 0, 16, 0) : new Thickness(0);
    }
}
