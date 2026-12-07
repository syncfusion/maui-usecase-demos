using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DepositConnect.Models;
using DepositConnect.Services;

namespace DepositConnect.ViewModels;

public sealed partial class ExploreProductsViewModel(
    IDepositValidationService validation,
    INavigationService navigation) : ObservableObject
{
    private static readonly CultureInfo Us = CultureInfo.GetCultureInfo("en-US");

    private IReadOnlyList<DepositProduct> _allProducts = [];

    [ObservableProperty]
    public partial int CategoryIndex { get; set; }

    [ObservableProperty]
    public partial string? ExpandedProductId { get; set; }

    [ObservableProperty]
    public partial string? SelectionMessage { get; set; }

    [ObservableProperty]
    public partial string SelectionStatus { get; set; } = "Select a product to open, or select 2–3 products to compare.";

    [ObservableProperty]
    public partial bool CanCompare { get; set; }

    [ObservableProperty]
    public partial bool CanOpen { get; set; }

    [ObservableProperty]
    public partial string OpenActionLabel { get; set; } = "Open Fixed Deposit";

    public ObservableCollection<ProductRowViewModel> Products { get; } = [];

    public IReadOnlyList<DepositProduct> SelectedProducts =>
        Products.Where(p => p.IsSelected).Select(p => p.Product).ToList();

    public void Load(IReadOnlyList<DepositProduct> products)
    {
        _allProducts = products;
        RebuildList();
    }

    partial void OnCategoryIndexChanged(int value)
    {
        ExpandedProductId = null;
        SelectionMessage = null;
        OpenActionLabel = value == 0 ? "Open Fixed Deposit" : "Start Recurring Deposit";
        RebuildList();
    }

    [RelayCommand]
    private void ToggleExpand(string? productId)
    {
        ExpandedProductId = ExpandedProductId == productId ? null : productId;
        foreach (var row in Products)
        {
            row.IsExpanded = row.Product.Id == ExpandedProductId;
        }
    }

    private void OnRowPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(ProductRowViewModel.IsSelected) || sender is not ProductRowViewModel row)
        {
            return;
        }

        if (row.IsSelected && Products.Count(p => p.IsSelected) > 3)
        {
            row.IsSelected = false;
            SelectionMessage = "You can compare up to 3 products.";
            return;
        }

        SelectionMessage = null;
        UpdateSelectionState();
    }

    [RelayCommand]
    private Task OpenSelectedAsync() =>
        CanOpen ? navigation.GoToAsync(Routes.OpenChoose) : Task.CompletedTask;

    private void RebuildList()
    {
        var type = CategoryIndex == 0 ? DepositType.Fixed : DepositType.Recurring;
        Products.Clear();
        foreach (var product in _allProducts.Where(p => p.Type == type))
        {
            var row = new ProductRowViewModel(product, Us);
            row.PropertyChanged += OnRowPropertyChanged;
            Products.Add(row);
        }
        UpdateSelectionState();
    }

    private void UpdateSelectionState()
    {
        var selected = SelectedProducts;
        CanOpen = selected.Count == 1;
        CanCompare = selected.Count is >= 2 and <= 3;

        SelectionStatus = selected.Count switch
        {
            0 => "Select a product to open, or select 2–3 products to compare.",
            1 => validation.Comparison(selected) ?? "1 product selected.",
            _ => $"{selected.Count} products selected for comparison."
        };
    }
}

public sealed partial class ProductRowViewModel(DepositProduct product, CultureInfo culture) : ObservableObject
{
    public DepositProduct Product { get; } = product;

    [ObservableProperty]
    public partial bool IsSelected { get; set; }

    [ObservableProperty]
    public partial bool IsExpanded { get; set; }

    public string Name => Product.Name;
    public string Purpose => Product.Purpose;
    public string RateText => $"{(Product.Rate * 100m):0.00}% p.a.";
    public string TenureText => Product.HasTenureRange
        ? $"{Product.TenureMonths.Min()}–{Product.TenureMonths.Max()} months"
        : $"{Product.DefaultTenureMonths} months";
    public string MinAmountText => Product.MinAmount.ToString("$#,##0", culture);
    public string Liquidity => Product.Liquidity;
    public string InterestPayout => Product.InterestPayout;
    public string EarlyClosureText => $"{(Product.EarlyClosureReduction * 100m):0.00}% p.a.";
}
