using DepositConnect.Services;
using DepositConnect.Views;
using Microsoft.Extensions.Logging;

namespace DepositConnect;

public partial class App : Application
{
    private readonly ISettingsService _settings;
    private readonly IThemeService _themes;

    public App(ISettingsService settings, IThemeService themes, ILogger<App> logger)
    {
        InitializeComponent();
        _settings = settings;
        _themes = themes;

        // Diagnostics: record exceptions that escape the UI (async void handlers) or are never observed,
        // so a sudden close or stall leaves a log entry with the exception and its stack.
        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
            logger.LogCritical(e.ExceptionObject as Exception, "Unhandled exception. Terminating: {Terminating}", e.IsTerminating);
        TaskScheduler.UnobservedTaskException += (_, e) =>
        {
            logger.LogError(e.Exception, "Unobserved task exception.");
            e.SetObserved();
        };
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
