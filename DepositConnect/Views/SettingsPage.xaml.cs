using DepositConnect.ViewModels;

namespace DepositConnect.Views;

public partial class SettingsPage : ContentPage
{
    public SettingsPage(SettingsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        ((SettingsViewModel)BindingContext).Load();
    }
}
