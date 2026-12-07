using DepositConnect.ViewModels;

namespace DepositConnect.Views;

public partial class OpenPlanPage : ContentPage
{
    private readonly DepositPlannerViewModel _viewModel;

    public OpenPlanPage(DepositPlannerViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override bool OnBackButtonPressed() =>
        _viewModel.HandleBackPressed() || base.OnBackButtonPressed();
}
