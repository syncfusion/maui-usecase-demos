using DepositConnect.ViewModels;

namespace DepositConnect.Views;

public partial class OpenChoosePage : ContentPage
{
    private readonly OpenDepositViewModel _viewModel;

    public OpenChoosePage(OpenDepositViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (_viewModel.Products.Count == 0)
        {
            await _viewModel.InitializeAsync();
        }
    }
}
