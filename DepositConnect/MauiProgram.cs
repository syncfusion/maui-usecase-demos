using Microsoft.Extensions.Logging;
using Syncfusion.Licensing;
using Syncfusion.Maui.Core.Hosting;
using Syncfusion.Maui.Toolkit.Hosting;
using DepositConnect.Services;
using DepositConnect.ViewModels;
using DepositConnect.Views;

namespace DepositConnect;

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
            .ConfigureSyncfusionToolkit()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("Inter-Regular.ttf", "InterRegular");
                fonts.AddFont("Inter-Medium.ttf", "InterMedium");
                fonts.AddFont("Inter-SemiBold.ttf", "InterSemiBold");
                fonts.AddFont("MaterialIconsOutlined-Regular.otf", "MaterialIcons");
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif

        builder.Services.AddSingleton<TimeProvider>(new DemoTimeProvider());
        builder.Services.AddSingleton<ISettingsService, SettingsService>();
        builder.Services.AddSingleton<IThemeService, ThemeService>();
        builder.Services.AddSingleton<INavigationService, NavigationService>();
        builder.Services.AddSingleton<IDepositDataService, DepositDataService>();
        builder.Services.AddSingleton<IDepositCalculationService, DepositCalculationService>();
        builder.Services.AddSingleton<IDepositValidationService, DepositValidationService>();
        builder.Services.AddSingleton<IDepositSessionService, DepositSessionService>();

        builder.Services.AddSingleton<ExploreProductsViewModel>();
        builder.Services.AddSingleton<DepositHubViewModel>();
        builder.Services.AddSingleton<DepositPlannerViewModel>();
        builder.Services.AddTransient<OpenDepositViewModel>();
        builder.Services.AddTransient<SettingsViewModel>();
        builder.Services.AddTransient<ProfileViewModel>();
        builder.Services.AddTransient<DepositDetailsViewModel>();

        builder.Services.AddTransient<DepositHubPage>();
        builder.Services.AddTransient<OpenChoosePage>();
        builder.Services.AddTransient<OpenPlanPage>();
        builder.Services.AddTransient<OpenCreatedPage>();
        builder.Services.AddTransient<SettingsPage>();
        builder.Services.AddTransient<ProfilePage>();
        builder.Services.AddTransient<DepositDetailsPage>();

        return builder.Build();
    }
}
