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
        return new Window(new AppShell());
    }
}
