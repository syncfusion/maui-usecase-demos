using DepositConnect.ViewModels;

namespace DepositConnect.Views.Controls;

public partial class ProductBand : ContentView
{
    public static readonly BindableProperty ProductProperty =
        BindableProperty.Create(nameof(Product), typeof(ProductRowViewModel), typeof(ProductBand));

    public static readonly BindableProperty IsDesktopProperty =
        BindableProperty.Create(nameof(IsDesktop), typeof(bool), typeof(ProductBand), true);

    public ProductRowViewModel? Product
    {
        get => (ProductRowViewModel?)GetValue(ProductProperty);
        set => SetValue(ProductProperty, value);
    }

    public bool IsDesktop
    {
        get => (bool)GetValue(IsDesktopProperty);
        set => SetValue(IsDesktopProperty, value);
    }

    public ProductBand()
    {
        InitializeComponent();
    }
}
