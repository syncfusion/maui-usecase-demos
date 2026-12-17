using System.Windows.Input;

namespace DepositConnect.Views.Controls;

public partial class PageTopBar : ContentView
{
    public static readonly BindableProperty PageTitleProperty =
        BindableProperty.Create(nameof(PageTitle), typeof(string), typeof(PageTopBar), string.Empty);

    public static readonly BindableProperty BackCommandProperty =
        BindableProperty.Create(nameof(BackCommand), typeof(ICommand), typeof(PageTopBar));

    public static readonly BindableProperty BackDescriptionProperty =
        BindableProperty.Create(nameof(BackDescription), typeof(string), typeof(PageTopBar), "Back");

    public string PageTitle
    {
        get => (string)GetValue(PageTitleProperty);
        set => SetValue(PageTitleProperty, value);
    }

    public ICommand? BackCommand
    {
        get => (ICommand?)GetValue(BackCommandProperty);
        set => SetValue(BackCommandProperty, value);
    }

    public string BackDescription
    {
        get => (string)GetValue(BackDescriptionProperty);
        set => SetValue(BackDescriptionProperty, value);
    }

    public PageTopBar()
    {
        InitializeComponent();
    }
}
