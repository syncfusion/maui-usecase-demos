using DepositConnect.Services;
using DepositConnect.Views;

namespace DepositConnect;

public partial class App : Application
{
    private readonly ISettingsService _settings;
    private readonly IThemeService _themes;

    public App(ISettingsService settings, IThemeService themes)
    {
        InitializeComponent();
        _settings = settings;
        _themes = themes;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        _themes.Apply(_settings.Theme);
        _settings.SetOsReduceMotion(OsMotionPreference.IsReduced());

        var window = new Window(new AppShell());
        // The OS preference is read again on resume, so a change made in system settings applies.
        window.Resumed += (_, _) => _settings.SetOsReduceMotion(OsMotionPreference.IsReduced());
        return window;
    }
}
