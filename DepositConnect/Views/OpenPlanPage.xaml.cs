using DepositConnect.ViewModels;

namespace DepositConnect.Views;

public partial class OpenPlanPage : ContentPage
{
    private const double DesktopBreakpoint = 768;

    private readonly DepositPlannerViewModel _viewModel;

    public OpenPlanPage(DepositPlannerViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override bool OnBackButtonPressed() =>
        _viewModel.HandleBackPressed() || base.OnBackButtonPressed();

    private void OnPageSizeChanged(object? sender, EventArgs e)
    {
        _viewModel.SetLayout(Width >= DesktopBreakpoint);
    }
}
