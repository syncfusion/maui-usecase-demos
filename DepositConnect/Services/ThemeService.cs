using Syncfusion.Maui.Toolkit.Themes;
using DepositConnect.Resources.Themes;

namespace DepositConnect.Services;

public interface IThemeService
{
    /// <summary>True when the dark theme is showing.</summary>
    bool IsDarkActive { get; }

    /// <summary>Raised after the active theme changes.</summary>
    event EventHandler? ActiveThemeChanged;

    void Apply(AppThemeChoice choice);
}

/// <summary>
/// Swaps the app's light or dark token dictionary and the Syncfusion theme at runtime.
/// The choice is always explicit (Light or Dark), so the app does not follow the device theme.
/// </summary>
public sealed class ThemeService : IThemeService
{
    private bool _appliedDark;

    public bool IsDarkActive => _appliedDark;

    public event EventHandler? ActiveThemeChanged;

    public void Apply(AppThemeChoice choice)
    {
        var app = Application.Current ?? throw new InvalidOperationException("Application is not running.");

        var useDark = choice == AppThemeChoice.Dark;
        app.UserAppTheme = useDark ? AppTheme.Dark : AppTheme.Light;
        ReplaceThemeDictionaries(app, useDark);

        _appliedDark = useDark;
        ActiveThemeChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Swaps the token dictionary for the matching light or dark one, and sets the Syncfusion
    /// VisualTheme on the existing Syncfusion dictionary. Both keep their merge positions.
    /// </summary>
    private static void ReplaceThemeDictionaries(Application app, bool useDark)
    {
        // MAUI exposes MergedDictionaries as ICollection; it is an ObservableCollection, which is also an IList.
        var merged = (IList<ResourceDictionary>)app.Resources.MergedDictionaries;

        var tokenIndex = IndexOfFirst(merged, d => d is LightTheme or DarkTheme);
        var tokens = useDark ? (ResourceDictionary)new DarkTheme() : new LightTheme();
        if (tokenIndex >= 0)
        {
            merged[tokenIndex] = tokens;
        }
        else
        {
            merged.Add(tokens);
        }

        // Same instance, VisualTheme changed in place: the pattern used by the Sprint Management sample
        // and the Syncfusion enum example in the theming guide.
        var syncfusion = merged.OfType<SyncfusionThemeResourceDictionary>().FirstOrDefault();
        if (syncfusion is null)
        {
            syncfusion = new SyncfusionThemeResourceDictionary();
            merged.Insert(0, syncfusion);
        }

        syncfusion.VisualTheme = useDark ? SfVisuals.MaterialDark : SfVisuals.MaterialLight;
    }

    private static int IndexOfFirst(IList<ResourceDictionary> dictionaries, Func<ResourceDictionary, bool> match)
    {
        for (var i = 0; i < dictionaries.Count; i++)
        {
            if (match(dictionaries[i]))
            {
                return i;
            }
        }

        return -1;
    }
}
