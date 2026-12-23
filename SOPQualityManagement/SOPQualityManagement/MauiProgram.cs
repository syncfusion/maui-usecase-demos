using Microsoft.Extensions.Logging;
using Syncfusion.Licensing;
using Syncfusion.Maui.Core.Hosting;
using SOPQualityManagement.Services;
using SOPQualityManagement.ViewModels;
using SOPQualityManagement.Views;

namespace SOPQualityManagement;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var licenseKey = Environment.GetEnvironmentVariable("SYNCFUSION_LICENSE_KEY");
        if (!string.IsNullOrWhiteSpace(licenseKey))
        {
            SyncfusionLicenseProvider.RegisterLicense(licenseKey);
        }

        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureSyncfusionCore()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("Inter-Regular.ttf", "InterRegular");
                fonts.AddFont("Inter-Medium.ttf", "InterMedium");
                fonts.AddFont("Inter-SemiBold.ttf", "InterSemiBold");
                fonts.AddFont("JetBrainsMono-Regular.ttf", "MonoRegular");
                fonts.AddFont("JetBrainsMono-Medium.ttf", "MonoMedium");
                fonts.AddFont("MaterialIconsOutlined-Regular.otf", "MaterialIcons");
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif

        builder.Services.AddSingleton(TimeProvider.System);
        builder.Services.AddSingleton(sp => new LocalDataService(
            Path.Combine(FileSystem.AppDataDirectory, "sop-data"),
            FileSystem.OpenAppPackageFileAsync,
            sp.GetRequiredService<ILogger<LocalDataService>>()));
        builder.Services.AddSingleton<SOPService>();
        builder.Services.AddSingleton<DocumentConversionService>();
        builder.Services.AddSingleton(FilePicker.Default);
        builder.Services.AddSingleton<NavigationService>();
        builder.Services.AddSingleton<LayoutState>();

        // ViewModels are singletons so a page keeps its state (for example unsaved upload input) while the app runs.
        builder.Services.AddSingleton<ShellViewModel>();
        builder.Services.AddSingleton<DashboardViewModel>();
        builder.Services.AddSingleton<UploadSOPViewModel>();
        builder.Services.AddSingleton<SOPEditorViewModel>();
        builder.Services.AddSingleton<ReviewViewModel>();
        builder.Services.AddSingleton<PublishViewModel>();
        builder.Services.AddSingleton<AuditTimelineViewModel>();

        builder.Services.AddSingleton<AppShell>();
        builder.Services.AddTransient<DashboardPage>();
        builder.Services.AddTransient<UploadSOPPage>();
        builder.Services.AddTransient<SOPEditorPage>();
        builder.Services.AddTransient<ReviewPage>();
        builder.Services.AddTransient<PublishPage>();
        builder.Services.AddTransient<AuditTimelinePage>();

        return builder.Build();
    }
}
