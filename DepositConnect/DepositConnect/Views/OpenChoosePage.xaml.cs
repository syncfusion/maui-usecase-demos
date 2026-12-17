using DepositConnect.ViewModels;

namespace DepositConnect.Views;

public partial class OpenChoosePage : ContentPage
{
    private readonly OpenDepositViewModel _viewModel;

    /// <summary>Typed view model for XAML bindings that reach it from inside templates.</summary>
    public OpenDepositViewModel ViewModel => _viewModel;

    public OpenChoosePage(OpenDepositViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    private void OnPageSizeChanged(object? sender, EventArgs e)
    {
        if (Width > 0)
        {
            _viewModel.SetLayout(Width >= 768);
        }
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.InitializeAsync();
    }
}
