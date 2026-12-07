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
}
