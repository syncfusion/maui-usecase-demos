using DepositConnect.ViewModels;

namespace DepositConnect.Views.Controls;

public partial class CommandBar : ContentView
{
    private bool _avatarMenuAttached;

    public CommandBar()
    {
        InitializeComponent();
    }

    protected override void OnBindingContextChanged()
    {
        base.OnBindingContextChanged();
        if (_avatarMenuAttached || BindingContext is not DepositHubViewModel viewModel)
        {
            return;
        }

        _avatarMenuAttached = true;
        PresentationSync.CloseViewModelWhenDismissed(
            AvatarPopup,
            () => AvatarPopup.IsOpen,
            () => viewModel.IsAvatarMenuOpen,
            () => viewModel.IsAvatarMenuOpen = false);
    }
}
