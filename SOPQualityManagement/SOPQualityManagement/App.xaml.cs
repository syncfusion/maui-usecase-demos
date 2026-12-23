using Microsoft.Extensions.Logging;

namespace SOPQualityManagement;

public partial class App : Application
{
    public App(ILogger<App> logger)
    {
        InitializeComponent();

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

    protected override Window CreateWindow(IActivationState? activationState) =>
        new(new ContentPage { Content = new Label { Text = "SOP and Quality Management Center" } });
}
