using DepositConnect.Controls;

namespace DepositConnect.Views.Controls;

/// <summary>
/// Three-step header for the Open New Deposit flow. Steps before Current show a check, Current shows its number.
/// </summary>
public partial class StepHeader : ContentView
{
    public static readonly BindableProperty CurrentProperty =
        BindableProperty.Create(nameof(Current), typeof(int), typeof(StepHeader), 1, propertyChanged: (b, _, _) => ((StepHeader)b).Refresh());

    public StepHeader()
    {
        InitializeComponent();
        Refresh();
    }

    public int Current
    {
        get => (int)GetValue(CurrentProperty);
        set => SetValue(CurrentProperty, value);
    }

    private void Refresh()
    {
        Paint(Step1Badge, 1);
        Paint(Step2Badge, 2);
        Paint(Step3Badge, 3);
    }

    private void Paint(Label badge, int step)
    {
        if (step < Current)
        {
            badge.Text = Icons.Check;
            badge.FontFamily = "MaterialIcons";
            badge.TextColor = Application.Current?.Resources.TryGetValue("OnPrimary", out var on) == true ? (Color)on : Colors.White;
            badge.BackgroundColor = Application.Current?.Resources.TryGetValue("Primary", out var p) == true ? (Color)p : Colors.Teal;
        }
        else
        {
            badge.Text = step.ToString();
            badge.FontFamily = "InterMedium";
            badge.TextColor = Application.Current?.Resources.TryGetValue("Primary", out var c) == true && step == Current ? (Color)c : Colors.Gray;
            badge.BackgroundColor = Colors.Transparent;
        }
    }
}
