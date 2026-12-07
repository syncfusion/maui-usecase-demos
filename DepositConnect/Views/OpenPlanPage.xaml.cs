using DepositConnect.ViewModels;

namespace DepositConnect.Views;

public partial class OpenPlanPage : ContentPage
{
    public OpenPlanPage(DepositPlannerViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
