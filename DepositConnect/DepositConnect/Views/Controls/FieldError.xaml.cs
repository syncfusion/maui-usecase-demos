namespace DepositConnect.Views.Controls;

public partial class FieldError : ContentView
{
    public static readonly BindableProperty TextProperty =
        BindableProperty.Create(nameof(Text), typeof(string), typeof(FieldError), string.Empty,
            propertyChanged: (bindable, _, newValue) => ((FieldError)bindable).OnTextChanged(newValue as string));

    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public FieldError()
    {
        InitializeComponent();
    }

    // Presentation only: show the row while a message exists, and announce a new message to screen readers (R10.5).
    private void OnTextChanged(string? message)
    {
        var hasMessage = !string.IsNullOrWhiteSpace(message);
        IsVisible = hasMessage;
        if (hasMessage)
        {
            SemanticScreenReader.Announce(message!);
        }
    }
}
