using SOPQualityManagement.ViewModels;

namespace SOPQualityManagement.Views;

/// <summary>Refreshes the page's ViewModel each time the page is shown.</summary>
public abstract class BasePage : ContentPage
{
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is PageViewModel vm)
        {
            await vm.OnAppearingAsync();
        }
    }
}
