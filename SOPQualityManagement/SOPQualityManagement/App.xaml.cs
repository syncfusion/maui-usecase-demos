using Microsoft.Extensions.Logging;

namespace SOPQualityManagement;

public partial class App : Application
{
    private readonly IServiceProvider _services;

    public App(IServiceProvider services, ILogger<App> logger)
    {
        InitializeComponent();
        _services = services;

        // Record exceptions that escape the UI (async void handlers) or are never observed,
        // so a sudden close leaves a log entry with the exception and its stack.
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
        var shell = _services.GetRequiredService<AppShell>();
        var window = new Window(shell) { Title = "SOP and Quality Management Center", MinimumWidth = 360 };
        window.SizeChanged += (_, _) => shell.OnWindowSizeChanged(window.Width);
        return window;
    }
}
