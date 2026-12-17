namespace DepositConnect.Services;

public enum AppThemeChoice
{
    Light,
    Dark
}

public interface ISettingsService
{
    AppThemeChoice Theme { get; set; }

    bool MaskBalances { get; set; }

    bool IsMotionReduced { get; }

    void SetOsReduceMotion(bool osPreference);
}

/// <summary>
/// Persists the theme and balance masking with Preferences. Motion is reduced only when the
/// operating system preference is on (there is no in-app switch).
/// </summary>
public sealed class SettingsService : ISettingsService
{
    private const string ThemeKey = "theme";
    private const string MaskKey = "maskBalances";

    private bool _osReduceMotion;

    public AppThemeChoice Theme
    {
        // A value saved by an earlier build (for example "System") is not a choice any more, so it reads as Light.
        get => Enum.TryParse<AppThemeChoice>(Preferences.Default.Get(ThemeKey, nameof(AppThemeChoice.Light)), out var theme)
            ? theme
            : AppThemeChoice.Light;
        set => Preferences.Default.Set(ThemeKey, value.ToString());
    }

    public bool MaskBalances
    {
        get => Preferences.Default.Get(MaskKey, false);
        set => Preferences.Default.Set(MaskKey, value);
    }

    public bool IsMotionReduced => _osReduceMotion;

    public void SetOsReduceMotion(bool osPreference) => _osReduceMotion = osPreference;
}
