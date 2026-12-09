using DepositConnect.ViewModels;
using DepositConnect.Views.Controls;

namespace DepositConnect.Views;

public partial class OpenPlanPage : ContentPage
{
    private const double DesktopBreakpoint = 768;

    private readonly DepositPlannerViewModel _viewModel;

    public OpenPlanPage(DepositPlannerViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;

        // SfBottomSheet content is not part of the page's binding tree, so give each body its view model explicitly.
        StartDateSheetContent.BindingContext = viewModel;
        ReviewSheetContent.BindingContext = viewModel;

        // Desktop: the date picker opens under the Start Date field (design: popup under the field).
        DatePopup.RelativeView = DesktopPlannerForm.StartDateAnchor;

        // Popups and sheets can close themselves (outside tap, overlay tap). Report that back to the view model.
        PresentationSync.CloseViewModelWhenDismissed(DatePopup, () => DatePopup.IsOpen, () => _viewModel.IsDatePickerDesktopOpen, () => _viewModel.CancelDatePickerCommand.Execute(null));
        PresentationSync.CloseViewModelWhenDismissed(DateSheet, () => DateSheet.IsOpen, () => _viewModel.IsDatePickerSheetOpen, () => _viewModel.CancelDatePickerCommand.Execute(null));
        PresentationSync.CloseViewModelWhenDismissed(ReviewPopup, () => ReviewPopup.IsOpen, () => _viewModel.IsReviewDesktopOpen, () => _viewModel.CloseReviewCommand.Execute(null));
        PresentationSync.CloseViewModelWhenDismissed(ReviewSheet, () => ReviewSheet.IsOpen, () => _viewModel.IsReviewSheetOpen, () => _viewModel.CloseReviewCommand.Execute(null));
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (Width > 0)
        {
            _viewModel.SetLayout(Width >= DesktopBreakpoint);
        }

        _viewModel.RefreshMotion();
    }

    protected override bool OnBackButtonPressed() =>
        _viewModel.HandleBackPressed() || base.OnBackButtonPressed();

    private void OnPageSizeChanged(object? sender, EventArgs e)
    {
        _viewModel.SetLayout(Width >= DesktopBreakpoint);
    }
}
