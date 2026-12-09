using System.ComponentModel;
using DepositConnect.ViewModels;

namespace DepositConnect.Views.Modals;

public partial class RenameModalContent : ContentView
{
    private DepositHubViewModel? _viewModel;

    public RenameModalContent()
    {
        InitializeComponent();
        // The view model is a singleton, so the handler must not outlive this view: attach while loaded, detach on unload.
        Loaded += (_, _) => Attach();
        Unloaded += (_, _) => Detach();
    }

    protected override void OnBindingContextChanged()
    {
        base.OnBindingContextChanged();
        Detach();
        _viewModel = BindingContext as DepositHubViewModel;
        if (IsLoaded)
        {
            Attach();
        }
    }

    private void Attach()
    {
        Detach();
        if (_viewModel is not null)
        {
            _viewModel.PropertyChanged += OnViewModelPropertyChanged;
        }
    }

    private void Detach()
    {
        if (_viewModel is not null)
        {
            _viewModel.PropertyChanged -= OnViewModelPropertyChanged;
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
