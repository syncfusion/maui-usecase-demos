using System.Collections.ObjectModel;
using Syncfusion.Maui.ProgressBar;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DepositConnect.Controls;
using DepositConnect.Models;
using DepositConnect.Services;

namespace DepositConnect.ViewModels;

public sealed partial class OpenDepositViewModel(
    ExploreProductsViewModel explore,
    DepositPlannerViewModel planner,
    INavigationService navigation,
    IThemeService themes,
    ISettingsService settings) : ObservableObject
{
    private static readonly CultureInfo Us = CultureInfo.GetCultureInfo("en-US");
    private IReadOnlyList<DepositProduct> _allProducts = [];

    [ObservableProperty]
    private int _typeIndex;

    [ObservableProperty]
    private int _activeStep;

    public ObservableCollection<StepProgressBarItem> StepItems { get; } = FlowSteps.Create();

    /// <summary>Step bar progress time: 200 ms, or 0 when Reduce Motion is on (R8.4).</summary>
    public double StepAnimationDuration => planner.PopupDuration;

    [ObservableProperty]
    private DepositProduct? _selectedProduct;

    [ObservableProperty]
    private string? _selectedProductName;

    [ObservableProperty]
    private string? _selectedProductIcon;

    [ObservableProperty]
    private string? _selectedProductPurpose;

    [ObservableProperty]
    private bool _canContinue;

    [ObservableProperty]
    private bool _isMobile;

    [ObservableProperty]
    private string? _selectedProductType;

    [ObservableProperty]
    private IReadOnlyList<SummaryRow> _selectedDetailRows = [];

    [ObservableProperty]
    private string? _selectedRateText;

    [ObservableProperty]
    private string? _selectedTenureLabel;

    [ObservableProperty]
    private string? _selectedTenureText;

    [ObservableProperty]
    private string? _selectedMinimumText;

    /// <summary>Mobile top bar theme icon: shows the icon for the theme the tap switches to.</summary>
    public string ThemeIcon => themes.IsDarkActive ? Icons.LightMode : Icons.DarkMode;

    public ObservableCollection<ProductRowViewModel> Products { get; } = [];

    public bool IsDesktop => !IsMobile;

    /// <summary>Design: the product cards sit side by side on desktop and stack on mobile.</summary>
    public int CardColumns => IsDesktop ? 3 : 1;

    public void SetLayout(bool isDesktop) => IsMobile = !isDesktop;

    partial void OnIsMobileChanged(bool value)
    {
        OnPropertyChanged(nameof(IsDesktop));
        OnPropertyChanged(nameof(CardColumns));
        FlowSteps.ApplyLabels(StepItems, value);
    }

    public Task InitializeAsync()
    {
        _allProducts = explore.AllProducts;
        var preselectedId = explore.TakePendingProductId();
        TypeIndex = explore.CategoryIndex;
        OnPropertyChanged(nameof(ThemeIcon));
        RebuildList();

        if (preselectedId is not null)
        {
            var row = Products.FirstOrDefault(p => p.Product.Id == preselectedId);
            if (row is not null)
            {
                SelectProduct(row);
            }
        }

        return Task.CompletedTask;
    }

    private void OnRowPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(ProductRowViewModel.IsSelected) && sender is ProductRowViewModel { IsSelected: true } row)
        {
            SelectProduct(row);
        }
    }

    partial void OnTypeIndexChanged(int value)
    {
        SelectedProduct = null;
        RebuildList();
    }

    [RelayCommand]
    private void SelectProduct(ProductRowViewModel? row)
    {
        if (row is null)
        {
            return;
        }

        foreach (var item in Products)
        {
            item.IsSelected = item == row;
        }

        SelectedProduct = row.Product;
        SelectedProductName = row.Name;
        SelectedProductIcon = row.Icon;
        SelectedProductPurpose = row.Purpose;
        SelectedProductType = row.Product.Type == DepositType.Fixed ? "Fixed Deposit" : "Recurring Deposit";
        SelectedRateText = row.RateText;
        SelectedTenureLabel = row.Product.Type == DepositType.Fixed ? "Fixed Tenure" : "Tenure";
        SelectedTenureText = row.TenureText;
        SelectedMinimumText = row.MinAmountText;
        SelectedDetailRows =
        [
            new("Annual Interest Rate", row.RateText),
            new("Tenure", row.TenureText),
            new("Minimum Opening Amount", row.MinAmountText),
            .. row.DetailRows,
        ];
        CanContinue = true;
    }

    [RelayCommand]
    private void ToggleTheme()
    {
        var choice = themes.IsDarkActive ? AppThemeChoice.Light : AppThemeChoice.Dark;
        settings.Theme = choice;
        themes.Apply(choice);
        OnPropertyChanged(nameof(ThemeIcon));
    }

    [RelayCommand]
    private Task BackToHubAsync() => navigation.GoToAsync($"//{Routes.Hub}");

    [RelayCommand]
    private Task ContinueToPlannerAsync()
    {
        if (!CanContinue || SelectedProduct is null)
        {
            return Task.CompletedTask;
        }

        planner.SetProduct(SelectedProduct);
        return navigation.GoToAsync(Routes.OpenPlan);
    }

    private void RebuildList()
    {
        var type = TypeIndex == 0 ? DepositType.Fixed : DepositType.Recurring;
        Products.Clear();
        foreach (var product in _allProducts.Where(p => p.Type == type))
        {
            var row = new ProductRowViewModel(product, Us);
            row.PropertyChanged += OnRowPropertyChanged;
            Products.Add(row);
        }

        CanContinue = false;
        if (Products.Count > 0)
        {
            SelectProduct(Products[0]);
        }
    }
}
