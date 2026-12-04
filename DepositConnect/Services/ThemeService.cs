using Syncfusion.Maui.Toolkit.Themes;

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
    private const string LightSource = "Resources/Themes/LightTheme.xaml";
    private const string DarkSource = "Resources/Themes/DarkTheme.xaml";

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
        var current = merged.FirstOrDefault(d => d.Source?.OriginalString is LightSource or DarkSource);
        var useDark = choice == AppThemeChoice.Dark
            || (choice == AppThemeChoice.System && app.RequestedTheme == AppTheme.Dark);
        var wanted = useDark ? DarkSource : LightSource;

        if (current?.Source?.OriginalString != wanted)
        {
            if (current is not null)
            {
                merged.Remove(current);
            }

            merged.Add(new ResourceDictionary { Source = new Uri(wanted, UriKind.Relative) });
        }

        var sfTheme = merged.OfType<SyncfusionThemeResourceDictionary>().FirstOrDefault();
        if (sfTheme is not null)
        {
            sfTheme.VisualTheme = useDark ? SfVisuals.MaterialDark : SfVisuals.MaterialLight;
        }
    }
}
