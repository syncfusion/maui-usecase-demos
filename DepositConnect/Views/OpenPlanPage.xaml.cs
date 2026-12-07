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

        // SfBottomSheet content is not part of the page's binding tree, so give each body its view model explicitly.
        StartDateSheetContent.BindingContext = viewModel;
        ReviewSheetContent.BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (Width > 0)
        {
            _viewModel.SetLayout(Width >= DesktopBreakpoint);
        }
    }

    protected override bool OnBackButtonPressed() =>
        _viewModel.HandleBackPressed() || base.OnBackButtonPressed();

    private void OnPageSizeChanged(object? sender, EventArgs e)
    {
        _viewModel.SetLayout(Width >= DesktopBreakpoint);
    }
}
