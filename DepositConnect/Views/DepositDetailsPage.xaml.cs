using DepositConnect.ViewModels;

namespace DepositConnect.Views;

[QueryProperty(nameof(DepositId), "id")]
public partial class DepositDetailsPage : ContentPage
{
    private readonly DepositDetailsViewModel _viewModel;

    public DepositDetailsPage(DepositDetailsViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    public string? DepositId
    {
        set => _viewModel.Load(value);
    }
}
