namespace DepositConnect.Views.Controls;

/// <summary>
/// Keeps a view model's open flag in step with a popup or bottom sheet that the control closes itself
/// (outside tap, overlay tap, swipe). A one-way IsOpen binding otherwise leaves the flag true, so the next
/// command toggles it back to false and the control never reopens or closes.
/// </summary>
public static class PresentationSync
{
    /// <param name="hostIsOpen">
    /// The host-specific flag that drives this presenter (for example IsActivityDesktopOpen, or IsActivitySheetOpen).
    /// It turns false when the layout switches between popup and sheet, so a resize closes the old host without
    /// closing the modal. Only a dismissal by the user, while the flag is still true, closes the view model.
    /// </param>
    public static void CloseViewModelWhenDismissed(
        BindableObject presenter,
        Func<bool> presenterIsOpen,
        Func<bool> hostIsOpen,
        Action closeViewModel)
    {
        presenter.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == "IsOpen" && !presenterIsOpen() && hostIsOpen())
            {
                closeViewModel();
            }
        };
    }
}
