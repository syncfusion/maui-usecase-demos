using SOPQualityManagement.Services;
using SOPQualityManagement.ViewModels;

namespace SOPQualityManagement;

/// <summary>
/// Sidebar navigation on wide windows (locked flyout), compact navigation below 900 dp (flyout opened from the top bar).
/// </summary>
public partial class AppShell : Shell
{
    private readonly LayoutState _layout;
    private readonly NavigationService _navigation;

    public AppShell(ShellViewModel viewModel, LayoutState layout, NavigationService navigation)
    {
        InitializeComponent();
        BindingContext = viewModel;
        _layout = layout;
        _navigation = navigation;
        ApplyLayout(layout.IsCompact);
        Navigated += (_, e) => _navigation.OnShellNavigated(e.Current.Location.OriginalString);
    }

    /// <summary>Called by the window whenever its size changes.</summary>
    public void OnWindowSizeChanged(double width)
    {
        if (width <= 0)
        {
            return;
        }
        var compact = width < LayoutState.CompactBreakpoint;
        if (compact != _layout.IsCompact || FlyoutBehavior != (compact ? FlyoutBehavior.Flyout : FlyoutBehavior.Locked))
        {
            ApplyLayout(compact);
        }
    }

    private void ApplyLayout(bool compact)
    {
        _layout.IsCompact = compact;
        FlyoutBehavior = compact ? FlyoutBehavior.Flyout : FlyoutBehavior.Locked;
    }
}
