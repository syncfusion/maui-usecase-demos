namespace DepositConnect.Views.Controls;

public partial class DetailRow : ContentView
{
    public static readonly BindableProperty LabelProperty =
        BindableProperty.Create(nameof(Label), typeof(string), typeof(DetailRow), string.Empty);

    public static readonly BindableProperty ValueProperty =
        BindableProperty.Create(nameof(Value), typeof(string), typeof(DetailRow), string.Empty);

    public static readonly BindableProperty AccentProperty =
        BindableProperty.Create(nameof(Accent), typeof(bool), typeof(DetailRow), false);

    public static readonly BindableProperty GoldProperty =
        BindableProperty.Create(nameof(Gold), typeof(bool), typeof(DetailRow), false);

    public static readonly BindableProperty EmphasisProperty =
        BindableProperty.Create(nameof(Emphasis), typeof(bool), typeof(DetailRow), false);

    public static readonly BindableProperty ShowDividerProperty =
        BindableProperty.Create(nameof(ShowDivider), typeof(bool), typeof(DetailRow), true);

    public string Label
    {
        get => (string)GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    public string Value
    {
        get => (string)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    public bool Accent
    {
        get => (bool)GetValue(AccentProperty);
        set => SetValue(AccentProperty, value);
    }

    public bool Gold
    {
        get => (bool)GetValue(GoldProperty);
        set => SetValue(GoldProperty, value);
    }

    public bool Emphasis
    {
        get => (bool)GetValue(EmphasisProperty);
        set => SetValue(EmphasisProperty, value);
    }

    public bool ShowDivider
    {
        get => (bool)GetValue(ShowDividerProperty);
        set => SetValue(ShowDividerProperty, value);
    }

    public DetailRow()
    {
        InitializeComponent();
    }
}
