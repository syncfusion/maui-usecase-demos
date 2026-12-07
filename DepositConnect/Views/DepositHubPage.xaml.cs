using DepositConnect.ViewModels;

namespace DepositConnect.Views;

public partial class DepositHubPage : ContentPage
{
    private const double DesktopBreakpoint = 768;

    private readonly DepositHubViewModel _viewModel;

    public DepositHubPage(DepositHubViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.LoadPreferences();
        if (!_viewModel.Deposits.Any() && !_viewModel.IsLoading)
        {
            await _viewModel.InitializeAsync();
        }
    }

    protected override bool OnBackButtonPressed() =>
        _viewModel.HandleBackPressed() || base.OnBackButtonPressed();

    private void OnPageSizeChanged(object? sender, EventArgs e)
    {
        _viewModel.SetLayout(Width >= DesktopBreakpoint);
    }
}
