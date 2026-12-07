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
    private bool _revertingSelection;
    private string? _pendingProductId;

    [ObservableProperty]
    private int _categoryIndex;

    [ObservableProperty]
    private string? _expandedProductId;

    [ObservableProperty]
    private string? _selectionMessage;

    [ObservableProperty]
    private string _selectionStatus = "Select a product to open, or select 2–3 products to compare.";

    [ObservableProperty]
    private bool _canCompare;

    [ObservableProperty]
    private bool _canOpen;

    [ObservableProperty]
    private string _openActionLabel = "Open Fixed Deposit";

    [ObservableProperty]
    private bool _isComparisonOpen;

    public ObservableCollection<ProductRowViewModel> Products { get; } = [];

    public ObservableCollection<ComparisonRow> ComparisonRows { get; } = [];

    public IReadOnlyList<DepositProduct> SelectedProducts =>
        Products.Where(p => p.IsSelected).Select(p => p.Product).ToList();

    public IReadOnlyList<DepositProduct> AllProducts => _allProducts;

    public void Load(IReadOnlyList<DepositProduct> products)
    {
        _allProducts = products;
        RebuildList();
    }

    /// <summary>
    /// Returns the product chosen by Open or Continue actions once, so the Open Deposit flow starts with it preselected.
    /// </summary>
    public string? TakePendingProductId()
    {
        var id = _pendingProductId;
        _pendingProductId = null;
        return id;
    }

    partial void OnCategoryIndexChanged(int value)
    {
        ExpandedProductId = null;
        SelectionMessage = null;
        OpenActionLabel = value == 0 ? "Open Fixed Deposit" : "Start Recurring Deposit";
        RebuildList();
    }

    [RelayCommand]
    private void Compare()
    {
        var selected = SelectedProducts;
        if (validation.Comparison(selected) is not null)
        {
            return;
        }

        var rows = selected.Select(p => new ProductRowViewModel(p, Us)).ToList();
        ComparisonRows.Clear();
        ComparisonRows.Add(new ComparisonRow(
            "Product",
            Cell(rows, 0, r => r.Name),
            Cell(rows, 1, r => r.Name),
            Cell(rows, 2, r => r.Name)));

        foreach (var (label, pick) in ComparisonFields(selected[0].Type))
        {
            ComparisonRows.Add(new ComparisonRow(
                label,
                Cell(rows, 0, pick),
                Cell(rows, 1, pick),
                Cell(rows, 2, pick)));
        }

        IsComparisonOpen = true;
    }

    [RelayCommand]
    private void CloseComparison() => IsComparisonOpen = false;

    private static string Cell(IReadOnlyList<ProductRowViewModel> rows, int index, Func<ProductRowViewModel, string> pick) =>
        index < rows.Count ? pick(rows[index]) : "—";

    private static IReadOnlyList<(string Label, Func<ProductRowViewModel, string> Pick)> ComparisonFields(DepositType type)
    {
        if (type == DepositType.Fixed)
        {
            return
            [
                ("Annual Interest Rate", r => r.RateRangeText),
                ("Tenure", r => r.TenureText),
                ("Minimum Opening Amount", r => r.MinAmountText),
                ("Contribution Method", r => r.Product.ContributionMethod),
                ("Liquidity", r => r.Liquidity),
                ("Interest Payout", r => r.InterestPayout),
                ("Early-Closure Adjustment", r => r.EarlyClosureText),
                ("Automatic Renewal", r => r.Product.AutomaticRenewal),
            ];
        }

        return
        [
            ("Annual Interest Rate", r => r.RateRangeText),
            ("Tenure", r => r.TenureText),
            ("Minimum Monthly Contribution", r => r.MinAmountText),
            ("Maximum Monthly Contribution", _ => "$5,000"),
            ("Contribution Frequency", r => r.Product.ContributionFrequency),
            ("Contribution Flexibility", r => r.Product.ContributionFlexibility),
            ("Liquidity", r => r.Liquidity),
            ("Early-Closure Adjustment", r => r.EarlyClosureText),
            ("Auto-Debit", r => r.Product.AutoDebit),
        ];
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

        if (_revertingSelection)
        {
            return;
        }

        if (row.IsSelected && Products.Count(p => p.IsSelected) > 3)
        {
            _revertingSelection = true;
            row.IsSelected = false;
            _revertingSelection = false;
            ShowSelectionMessage("You can compare up to 3 products.");
            return;
        }

        SelectionMessage = null;
        UpdateSelectionState();
    }

    private async void ShowSelectionMessage(string message)
    {
        SelectionMessage = message;
        await Task.Delay(TimeSpan.FromSeconds(3));
        if (SelectionMessage == message)
        {
            SelectionMessage = null;
        }
    }

    [RelayCommand]
    private Task OpenSelectedAsync()
    {
        if (!CanOpen)
        {
            return Task.CompletedTask;
        }

        _pendingProductId = SelectedProducts[0].Id;
        return navigation.GoToAsync(Routes.OpenChoose);
    }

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

public sealed record ComparisonRow(string Feature, string First, string Second, string Third);

public sealed partial class ProductRowViewModel(DepositProduct product, CultureInfo culture) : ObservableObject
{
    public DepositProduct Product { get; } = product;

    [ObservableProperty]
    private bool _isSelected;

    [ObservableProperty]
    private bool _isExpanded;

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

    public string RateRangeText => Product.RateMin == Product.RateMax
        ? $"{(Product.RateMin * 100m):0.00}% p.a."
        : $"{(Product.RateMin * 100m):0.00}% – {(Product.RateMax * 100m):0.00}% p.a.";

    public IReadOnlyList<SummaryRow> DetailRows
    {
        get
        {
            if (Product.Type == DepositType.Fixed)
            {
                return new List<SummaryRow>
                {
                    new("Rate Range", RateRangeText),
                    new("Contribution Method", Product.ContributionMethod),
                    new("Liquidity", Product.Liquidity),
                    new("Interest Payout", Product.InterestPayout),
                    new("Early-Closure Adjustment", EarlyClosureText),
                    new("Automatic Renewal", Product.AutomaticRenewal),
                };
            }

            return new List<SummaryRow>
            {
                new("Rate Range", RateRangeText),
                new("Contribution Frequency", Product.ContributionFrequency),
                new("Contribution Flexibility", Product.ContributionFlexibility),
                new("Liquidity", Product.Liquidity),
                new("Early-Closure Adjustment", EarlyClosureText),
                new("Auto-Debit", Product.AutoDebit),
            };
        }
    }
}
