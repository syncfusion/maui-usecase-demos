using DepositConnect.ViewModels;

namespace DepositConnect.Views;

public partial class OpenCreatedPage : ContentPage
{
    public OpenCreatedPage(DepositPlannerViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        // R10.5: announce the created deposit to screen readers.
        if (BindingContext is DepositPlannerViewModel { CreatedTitle: { Length: > 0 } title })
        {
            SemanticScreenReader.Announce(title);
        }
    }
}
