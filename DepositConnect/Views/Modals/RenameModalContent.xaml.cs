using System.ComponentModel;
using DepositConnect.ViewModels;

namespace DepositConnect.Views.Modals;

public partial class RenameModalContent : ContentView
{
    public RenameModalContent()
    {
        InitializeComponent();
    }

    protected override void OnBindingContextChanged()
    {
        base.OnBindingContextChanged();
        if (BindingContext is DepositHubViewModel viewModel)
        {
            viewModel.PropertyChanged += OnViewModelPropertyChanged;
        }
    }

    // Releases the keyboard when the rename modal closes, so the system input bar does not stay on screen.
    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(DepositHubViewModel.Modal)
            && sender is DepositHubViewModel { Modal: not ActiveModal.Rename })
        {
            RenameEntry.Unfocus();
        }
    }
}
