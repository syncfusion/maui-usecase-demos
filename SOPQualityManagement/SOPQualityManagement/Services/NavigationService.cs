using CommunityToolkit.Mvvm.ComponentModel;

namespace SOPQualityManagement.Services;

public static class Routes
{
    public const string Dashboard = "dashboard";
    public const string Upload = "upload";
    public const string Editor = "editor";
    public const string Review = "review";
    public const string Publish = "publish";
    public const string Timeline = "timeline";
}

/// <summary>Window-width state shared by the shell and the pages: compact below 900 dp.</summary>
public sealed partial class LayoutState : ObservableObject
{
    public const double CompactBreakpoint = 900;

    [ObservableProperty]
    private bool _isCompact = DeviceInfo.Idiom == DeviceIdiom.Phone;
}

/// <summary>Moves between the six top-level pages and remembers where the user came from for Back.</summary>
public sealed class NavigationService
{
    private readonly Stack<string> _history = new();

    public string CurrentRoute { get; private set; } = Routes.Dashboard;

    public event EventHandler? Navigated;

    public async Task GoToAsync(string route)
    {
        if (Shell.Current is not { } shell)
        {
            return;
        }
        if (shell.FlyoutBehavior == FlyoutBehavior.Flyout)
        {
            shell.FlyoutIsPresented = false;
        }
        if (route == CurrentRoute)
        {
            return;
        }
        _history.Push(CurrentRoute);
        await GoAsync(shell, route);
    }

    public async Task GoBackAsync()
    {
        if (Shell.Current is not { } shell)
        {
            return;
        }
        var target = _history.Count > 0 ? _history.Pop() : Routes.Dashboard;
        await GoAsync(shell, target);
    }

    /// <summary>Keeps CurrentRoute right when the shell navigates by itself (for example the Android back gesture).</summary>
    public void OnShellNavigated(string location)
    {
        var route = location.Trim('/').Split('/').LastOrDefault();
        if (!string.IsNullOrEmpty(route) && route != CurrentRoute)
        {
            CurrentRoute = route;
            Navigated?.Invoke(this, EventArgs.Empty);
        }
    }

    private async Task GoAsync(Shell shell, string route)
    {
        CurrentRoute = route;
        Navigated?.Invoke(this, EventArgs.Empty);
        await shell.GoToAsync($"//{route}");
    }
}
