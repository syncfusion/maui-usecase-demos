using DepositConnect.ViewModels;

namespace DepositConnect.Views.Controls;

public partial class DepositBand : ContentView
{
    public static readonly BindableProperty RowProperty =
        BindableProperty.Create(nameof(Row), typeof(DepositRowViewModel), typeof(DepositBand));

    public static readonly BindableProperty IsDesktopProperty =
        BindableProperty.Create(nameof(IsDesktop), typeof(bool), typeof(DepositBand), true);

    public DepositRowViewModel? Row
    {
        get => (DepositRowViewModel?)GetValue(RowProperty);
        set => SetValue(RowProperty, value);
    }

    public bool IsDesktop
    {
        get => (bool)GetValue(IsDesktopProperty);
        set => SetValue(IsDesktopProperty, value);
    }

    public DepositBand()
    {
        InitializeComponent();
    }
}
