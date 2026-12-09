using DepositConnect.ViewModels;
using DepositConnect.Views.Controls;

namespace DepositConnect.Views;

[QueryProperty(nameof(ModalAction), "modal")]
[QueryProperty(nameof(ModalDepositId), "id")]
[QueryProperty(nameof(Tab), "tab")]
public partial class DepositHubPage : ContentPage
{
    private const double DesktopBreakpoint = 768;

    private readonly DepositHubViewModel _viewModel;

    /// <summary>Typed view model for XAML bindings that reach it from inside templates.</summary>
    public DepositHubViewModel ViewModel => _viewModel;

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

    /// <summary>"deposits" from the planner's View My Deposits: open the hub on the My Deposits tab (index 0).</summary>
    public string? Tab
    {
        set
        {
            if (value == "deposits")
            {
                _viewModel.SelectedTabIndex = 0;
            }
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
        ProductDetailsSheetContent.BindingContext = viewModel;

        // Popups and sheets can close themselves (outside tap, overlay tap). Report that back to the view model.
        PresentationSync.CloseViewModelWhenDismissed(ActivityPopup, () => ActivityPopup.IsOpen, () => _viewModel.IsActivityDesktopOpen, () => _viewModel.CloseModalCommand.Execute(null));
        PresentationSync.CloseViewModelWhenDismissed(RenamePopup, () => RenamePopup.IsOpen, () => _viewModel.IsRenameDesktopOpen, () => _viewModel.CloseModalCommand.Execute(null));
        PresentationSync.CloseViewModelWhenDismissed(ClosurePopup, () => ClosurePopup.IsOpen, () => _viewModel.IsClosureDesktopOpen, () => _viewModel.CloseModalCommand.Execute(null));
        PresentationSync.CloseViewModelWhenDismissed(ComparisonPopup, () => ComparisonPopup.IsOpen, () => _viewModel.IsComparisonDesktopOpen, () => _viewModel.Explore.CloseComparisonCommand.Execute(null));
        PresentationSync.CloseViewModelWhenDismissed(ActivitySheet, () => ActivitySheet.IsOpen, () => _viewModel.IsActivitySheetOpen, () => _viewModel.CloseModalCommand.Execute(null));
        PresentationSync.CloseViewModelWhenDismissed(RenameSheet, () => RenameSheet.IsOpen, () => _viewModel.IsRenameSheetOpen, () => _viewModel.CloseModalCommand.Execute(null));
        PresentationSync.CloseViewModelWhenDismissed(ClosureSheet, () => ClosureSheet.IsOpen, () => _viewModel.IsClosureSheetOpen, () => _viewModel.CloseModalCommand.Execute(null));
        PresentationSync.CloseViewModelWhenDismissed(ComparisonSheet, () => ComparisonSheet.IsOpen, () => _viewModel.IsComparisonSheetOpen, () => _viewModel.Explore.CloseComparisonCommand.Execute(null));
        PresentationSync.CloseViewModelWhenDismissed(ProductDetailsSheet, () => ProductDetailsSheet.IsOpen, () => _viewModel.Explore.IsDetailsSheetVisible, () => _viewModel.Explore.CloseDetailsCommand.Execute(null));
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
