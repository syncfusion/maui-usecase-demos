using System.Collections.ObjectModel;
using Syncfusion.Maui.ProgressBar;

namespace DepositConnect.Controls;

/// <summary>
/// Step items for the Open New Deposit flow, shown by SfStepProgressBar.
/// </summary>
public static class FlowSteps
{
    public static ObservableCollection<StepProgressBarItem> Create() =>
    [
        new StepProgressBarItem { PrimaryText = "Choose Product" },
        new StepProgressBarItem { PrimaryText = "Configure Deposit" },
        new StepProgressBarItem { PrimaryText = "Review & Create" }
    ];

    /// <summary>Mobile uses the short labels from the spec (Choose, Configure, Review).</summary>
    public static void ApplyLabels(IList<StepProgressBarItem> items, bool isMobile)
    {
        string[] labels = isMobile
            ? ["Choose", "Configure", "Review"]
            : ["Choose Product", "Configure Deposit", "Review & Create"];

        for (var i = 0; i < items.Count && i < labels.Length; i++)
        {
            items[i].PrimaryText = labels[i];
        }
    }
}
