using DepositConnect.ViewModels;

namespace DepositConnect.Views;

public partial class OpenCreatedPage : ContentPage
{
    public OpenCreatedPage(DepositPlannerViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
