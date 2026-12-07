using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DepositConnect.Services;

namespace DepositConnect.ViewModels;

public sealed partial class SettingsViewModel(
    ISettingsService settings,
    IThemeService themeService,
    INavigationService navigation) : ObservableObject
{
    [ObservableProperty]
    private int _themeIndex;

    [ObservableProperty]
    private bool _maskBalances;

    [ObservableProperty]
    private bool _reduceMotion;

    public void Load()
    {
        ThemeIndex = (int)settings.Theme;
        MaskBalances = settings.MaskBalances;
        ReduceMotion = settings.ReduceMotion;
    }

    partial void OnThemeIndexChanged(int value)
    {
        var choice = (AppThemeChoice)value;
        settings.Theme = choice;
        themeService.Apply(choice);
    }

    partial void OnMaskBalancesChanged(bool value) => settings.MaskBalances = value;

    partial void OnReduceMotionChanged(bool value) => settings.ReduceMotion = value;

    [RelayCommand]
    private Task BackAsync() => navigation.BackAsync();
}
