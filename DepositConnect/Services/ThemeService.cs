using Syncfusion.Maui.Toolkit.Themes;
using DepositConnect.Resources.Themes;

namespace DepositConnect.Services;

public interface IThemeService
{
    void Apply(AppThemeChoice choice);
}

/// <summary>
/// Swaps the merged light or dark token dictionary and Syncfusion theme at runtime.
/// </summary>
public sealed class ThemeService : IThemeService
{
    public void Apply(AppThemeChoice choice)
    {
        var app = Application.Current ?? throw new InvalidOperationException("Application is not running.");

        app.UserAppTheme = choice switch
        {
            AppThemeChoice.Light => AppTheme.Light,
            AppThemeChoice.Dark => AppTheme.Dark,
            _ => AppTheme.Unspecified
        };

        var merged = app.Resources.MergedDictionaries;
        var useDark = choice == AppThemeChoice.Dark
            || (choice == AppThemeChoice.System && app.RequestedTheme == AppTheme.Dark);

        var current = merged.FirstOrDefault(d => d is LightTheme or DarkTheme);
        var wantedIsDark = useDark;
        var currentIsDark = current is DarkTheme;
        if (current is null || currentIsDark != wantedIsDark)
        {
            if (current is not null)
            {
                merged.Remove(current);
            }

            merged.Add(wantedIsDark ? new DarkTheme() : new LightTheme());
        }

        var sfTheme = merged.OfType<SyncfusionThemeResourceDictionary>().FirstOrDefault();
        if (sfTheme is not null)
        {
            sfTheme.VisualTheme = useDark ? SfVisuals.MaterialDark : SfVisuals.MaterialLight;
        }
    }
}
