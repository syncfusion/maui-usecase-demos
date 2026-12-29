using System.Windows.Input;

namespace SOPQualityManagement.Controls;

/// <summary>An inline error or information message with a dismiss button. Hidden while the message is empty.</summary>
public partial class MessageBanner : ContentView
{
    public static readonly BindableProperty MessageProperty = BindableProperty.Create(
        nameof(Message), typeof(string), typeof(MessageBanner), null, propertyChanged: (b, _, _) => ((MessageBanner)b).Apply());

    public static readonly BindableProperty IsErrorProperty = BindableProperty.Create(
        nameof(IsError), typeof(bool), typeof(MessageBanner), false, propertyChanged: (b, _, _) => ((MessageBanner)b).Apply());

    public static readonly BindableProperty DismissCommandProperty = BindableProperty.Create(
        nameof(DismissCommand), typeof(ICommand), typeof(MessageBanner));

    public MessageBanner()
    {
        InitializeComponent();
        Apply();
    }

    public string? Message
    {
        get => (string?)GetValue(MessageProperty);
        set => SetValue(MessageProperty, value);
    }

    public bool IsError
    {
        get => (bool)GetValue(IsErrorProperty);
        set => SetValue(IsErrorProperty, value);
    }

    public ICommand? DismissCommand
    {
        get => (ICommand?)GetValue(DismissCommandProperty);
        set => SetValue(DismissCommandProperty, value);
    }

    private void Apply()
    {
        IsVisible = !string.IsNullOrWhiteSpace(Message);
        var resources = Application.Current!.Resources;
        Box.BackgroundColor = (Color)resources[IsError ? "ErrorBackground" : "InfoBackground"];
        Box.Stroke = (Color)resources[IsError ? "Error" : "Primary"];
        Glyph.Text = IsError ? Icons.Error : Icons.Info;
        Glyph.TextColor = (Color)resources[IsError ? "Error" : "Primary"];
        SemanticProperties.SetDescription(this, Message);
    }
}
