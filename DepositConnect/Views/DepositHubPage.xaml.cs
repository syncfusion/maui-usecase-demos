using DepositConnect.ViewModels;

namespace DepositConnect.Views;

[QueryProperty(nameof(ModalAction), "modal")]
[QueryProperty(nameof(ModalDepositId), "id")]
public partial class DepositHubPage : ContentPage
{
    private const double DesktopBreakpoint = 768;

    private readonly DepositHubViewModel _viewModel;

    private string? _modalAction;
    private string? _modalDepositId;

    /// <summary>Rename or closure requested from the mobile details page.</summary>
    public string? ModalAction
    {
        set
        {
            _modalAction = value;
            ApplyModalRequest();
        }
    }

    public string? ModalDepositId
    {
        set
        {
            _modalDepositId = value;
            ApplyModalRequest();
        }
    }

    public DepositHubPage(DepositHubViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;

        // SfBottomSheet content is not part of the page's binding tree, so give each body its view model explicitly.
        ActivitySheetContent.BindingContext = viewModel;
        ComparisonSheetContent.BindingContext = viewModel;
        RenameSheetContent.BindingContext = viewModel;
        ClosureSheetContent.BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (Width > 0)
        {
            _viewModel.SetLayout(Width >= DesktopBreakpoint);
        }

        _viewModel.LoadPreferences();
        if (!_viewModel.Deposits.Any() && !_viewModel.IsLoading)
        {
            await _viewModel.InitializeAsync();
        }
    }

    protected override bool OnBackButtonPressed() =>
        _viewModel.HandleBackPressed() || base.OnBackButtonPressed();

    private void ApplyModalRequest()
    {
        if (_modalAction is null || _modalDepositId is null)
        {
            return;
        }

        _viewModel.OpenFromRoute(_modalAction, _modalDepositId);
        _modalAction = null;
        _modalDepositId = null;
    }

    private void OnPageSizeChanged(object? sender, EventArgs e)
    {
        _viewModel.SetLayout(Width >= DesktopBreakpoint);
    }
}
