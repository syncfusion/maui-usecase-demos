using Syncfusion.Maui.Toolkit.Themes;
using DepositConnect.Resources.Themes;

namespace DepositConnect.Services;

public interface IThemeService
{
    /// <summary>True when the dark theme is showing, whether chosen or followed from the device.</summary>
    bool IsDarkActive { get; }

    /// <summary>Raised after the active theme changes, including when the device theme changes under System.</summary>
    event EventHandler? ActiveThemeChanged;

    void Apply(AppThemeChoice choice);
}

/// <summary>
/// Swaps the merged light or dark token dictionary and Syncfusion theme at runtime.
/// Under System it follows the device theme, including changes made while the app runs.
/// </summary>
public sealed class ThemeService : IThemeService
{
    private AppThemeChoice _choice = AppThemeChoice.System;
    private bool _appliedDark;

    public bool IsDarkActive => IsDark(_choice);

    public event EventHandler? ActiveThemeChanged;

    public void Apply(AppThemeChoice choice)
    {
        var app = Application.Current ?? throw new InvalidOperationException("Application is not running.");

        _choice = choice;
        app.RequestedThemeChanged -= OnRequestedThemeChanged;
        app.RequestedThemeChanged += OnRequestedThemeChanged;

        app.UserAppTheme = choice switch
        {
            AppThemeChoice.Light => AppTheme.Light,
            AppThemeChoice.Dark => AppTheme.Dark,
            _ => AppTheme.Unspecified
        };

        var useDark = IsDark(choice);
        var merged = app.Resources.MergedDictionaries;
        var current = merged.FirstOrDefault(d => d is LightTheme or DarkTheme);
        if (current is null || (current is DarkTheme) != useDark)
        {
            if (current is not null)
            {
                merged.Remove(current);
            }

            merged.Add(useDark ? new DarkTheme() : new LightTheme());
        }

        var sfTheme = merged.OfType<SyncfusionThemeResourceDictionary>().FirstOrDefault();
        if (sfTheme is not null)
        {
            sfTheme.VisualTheme = useDark ? SfVisuals.MaterialDark : SfVisuals.MaterialLight;
        }

        _appliedDark = useDark;
        ActiveThemeChanged?.Invoke(this, EventArgs.Empty);
    }

    private void OnRequestedThemeChanged(object? sender, AppThemeChangedEventArgs e)
    {
        if (_choice == AppThemeChoice.System && IsDark(_choice) != _appliedDark)
        {
            Apply(_choice);
        }
    }

    private static bool IsDark(AppThemeChoice choice) =>
        choice == AppThemeChoice.Dark
        || (choice == AppThemeChoice.System && Application.Current?.RequestedTheme == AppTheme.Dark);
}
