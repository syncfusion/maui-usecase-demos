using DepositConnect.ViewModels;
using Syncfusion.Maui.Sliders;

namespace DepositConnect.Views.Controls;

public partial class PlannerForm : ContentView
{
    public PlannerForm()
    {
        InitializeComponent();
    }

    private void OnSliderLabelCreated(object? sender, SliderLabelCreatedEventArgs e)
    {
        if (BindingContext is DepositPlannerViewModel planner)
        {
            e.Text = planner.FilterSliderLabel(e.Text);
        }
    }
}
