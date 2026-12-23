using Microsoft.Extensions.Logging;
using Syncfusion.Licensing;
using Syncfusion.Maui.Core.Hosting;
using SOPQualityManagement.Services;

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

        return builder.Build();
    }
}
