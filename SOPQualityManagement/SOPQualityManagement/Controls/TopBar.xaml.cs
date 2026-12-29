using System.Windows.Input;

namespace SOPQualityManagement.Controls;

/// <summary>
/// The app header: app name, ".NET MAUI · Syncfusion" label and the current sample user.
/// In the compact layout it adds a menu button and, except on the Dashboard, a back button.
/// </summary>
public partial class TopBar : ContentView
{
    public static readonly BindableProperty IsCompactProperty = BindableProperty.Create(
        nameof(IsCompact), typeof(bool), typeof(TopBar), false, propertyChanged: OnLayoutChanged);

    public static readonly BindableProperty ShowBackProperty = BindableProperty.Create(
        nameof(ShowBack), typeof(bool), typeof(TopBar), true, propertyChanged: OnLayoutChanged);

    public static readonly BindableProperty BackCommandProperty =
        BindableProperty.Create(nameof(BackCommand), typeof(ICommand), typeof(TopBar));

    public TopBar()
    {
        InitializeComponent();
    }

    public bool IsCompact
    {
        get => (bool)GetValue(IsCompactProperty);
        set => SetValue(IsCompactProperty, value);
    }

    public bool ShowBack
    {
        get => (bool)GetValue(ShowBackProperty);
        set => SetValue(ShowBackProperty, value);
    }

    public ICommand? BackCommand
    {
        get => (ICommand?)GetValue(BackCommandProperty);
        set => SetValue(BackCommandProperty, value);
    }

    public bool ShowBackButton => IsCompact && ShowBack;

    public string AppTitle => IsCompact ? "SOP & Quality Center" : "SOP and Quality Management Center";

    private static void OnLayoutChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var bar = (TopBar)bindable;
        bar.OnPropertyChanged(nameof(ShowBackButton));
        bar.OnPropertyChanged(nameof(AppTitle));
    }

    private void OnMenuClicked(object? sender, EventArgs e)
    {
        if (Shell.Current is { } shell)
        {
            shell.FlyoutIsPresented = true;
        }
    }
}
