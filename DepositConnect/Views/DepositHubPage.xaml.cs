using DepositConnect.ViewModels;

namespace DepositConnect.Views;

public partial class DepositHubPage : ContentPage
{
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
        if (!_viewModel.Deposits.Any())
        {
            await _viewModel.InitializeAsync();
        }
    }
}
