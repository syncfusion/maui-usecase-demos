using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using SOPQualityManagement.Models;
using SOPQualityManagement.Services;

namespace SOPQualityManagement.ViewModels;

/// <summary>Shared state of the six pages: layout mode, inline messages, safe command execution and navigation.</summary>
public abstract partial class PageViewModel : ObservableObject
{
    protected PageViewModel(SOPService sops, NavigationService navigation, LayoutState layout, ILogger logger)
    {
        Sops = sops;
        Navigation = navigation;
        Logger = logger;
        _isCompact = layout.IsCompact;
        layout.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(LayoutState.IsCompact))
            {
                IsCompact = layout.IsCompact;
            }
        };
    }

    protected SOPService Sops { get; }
    protected NavigationService Navigation { get; }
    protected ILogger Logger { get; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsDesktop))]
    private bool _isCompact;

    public bool IsDesktop => !IsCompact;

    [ObservableProperty]
    private string? _errorMessage;

    [ObservableProperty]
    private string? _infoMessage;

    public async Task OnAppearingAsync()
    {
        await RunAsync(async () =>
        {
            await Sops.InitializeAsync();
            await RefreshAsync();
        });
    }

    /// <summary>Reloads the page's data from SOPService.</summary>
    protected abstract Task RefreshAsync();

    [RelayCommand]
    private Task GoBack() => Navigation.GoBackAsync();

    [RelayCommand]
    private void DismissMessage()
    {
        ErrorMessage = null;
        InfoMessage = null;
    }

    /// <summary>Shows a workflow result inline: the message as info on success, as an error otherwise.</summary>
    protected void Show(WorkflowResult result)
    {
        ErrorMessage = result.Success ? null : result.Message;
        InfoMessage = result.Success ? result.Message : null;
    }

    /// <summary>Runs an operation and turns any exception into a logged, visible message so the app keeps running.</summary>
    protected async Task RunAsync(Func<Task> action)
    {
        try
        {
            await action();
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Operation failed on {Page}.", GetType().Name);
            ErrorMessage = $"Something went wrong: {ex.Message}";
        }
    }
}
