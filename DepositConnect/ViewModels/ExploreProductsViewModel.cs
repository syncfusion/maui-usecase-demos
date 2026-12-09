using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DepositConnect.Controls;
using DepositConnect.Models;
using DepositConnect.Services;

namespace DepositConnect.ViewModels;

public sealed partial class ExploreProductsViewModel(
    IDepositValidationService validation,
    INavigationService navigation) : ObservableObject
{
    private static readonly CultureInfo Us = CultureInfo.GetCultureInfo("en-US");

    private IReadOnlyList<DepositProduct> _allProducts = [];
    private IReadOnlyList<DepositProduct> _comparedProducts = [];
    private bool _revertingSelection;
    private string? _pendingProductId;
    private DepositType _comparedType = DepositType.Fixed;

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

    [ObservableProperty]
    private bool _isDesktop = true;

    [ObservableProperty]
    private bool _isDetailsSheetOpen;

    [ObservableProperty]
    private ProductRowViewModel? _detailsRow;

    [ObservableProperty]
    private int _comparisonPage;

    [ObservableProperty]
    private int _selectedComparisonIndex = -1;

    public ObservableCollection<ProductRowViewModel> Products { get; } = [];

    public ObservableCollection<ComparisonRow> ComparisonRows { get; } = [];

    /// <summary>Column headers of the comparison grid: product name, visibility on mobile, and selection state.</summary>
    public ComparisonHeader[] ComparisonHeaders { get; } = [new(), new(), new()];

    public IReadOnlyList<DepositProduct> SelectedProducts =>
        Products.Where(p => p.IsSelected).Select(p => p.Product).ToList();

    public IReadOnlyList<DepositProduct> AllProducts => _allProducts;

    public bool IsMobile => !IsDesktop;

    public bool IsDetailsSheetVisible => IsDetailsSheetOpen && IsMobile;

    public bool ShowComparisonPager => IsMobile && _comparedProducts.Count == 3;

    public bool CanPageBack => ComparisonPage > 0;

    public bool CanPageForward => ComparisonPage < 1;

    public string ComparisonPageText => ComparisonPage == 0 ? "1–2 of 3" : "2–3 of 3";

    /// <summary>Mobile sheet title (design): "Compare Fixed Deposits"; desktop keeps "Compare Products".</summary>
    public string ComparisonTitle => IsMobile
        ? (_comparedType == DepositType.Fixed ? "Compare Fixed Deposits" : "Compare Recurring Deposits")
        : "Compare Products";

    public string ComparisonHint => ShowComparisonPager
        ? "Swipe or switch columns to compare all 3 products."
        : "Review key differences and select one product to continue.";

    public bool CanContinueComparison => SelectedComparisonIndex >= 0;

    public string DetailsOpenLabel => DetailsRow?.Product.Type == DepositType.Recurring
        ? "Start Recurring Deposit"
        : "Open Fixed Deposit";

    public void Load(IReadOnlyList<DepositProduct> products)
    {
        _allProducts = products;
        RebuildList();
    }

    public void SetLayout(bool isDesktop) => IsDesktop = isDesktop;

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

    partial void OnIsDesktopChanged(bool value)
    {
        OnPropertyChanged(nameof(IsMobile));
        OnPropertyChanged(nameof(IsDetailsSheetVisible));
        UpdateComparisonColumns();
    }

    partial void OnIsDetailsSheetOpenChanged(bool value) => OnPropertyChanged(nameof(IsDetailsSheetVisible));

    partial void OnDetailsRowChanged(ProductRowViewModel? value) => OnPropertyChanged(nameof(DetailsOpenLabel));

    partial void OnComparisonPageChanged(int value) => UpdateComparisonColumns();

    partial void OnSelectedComparisonIndexChanged(int value)
    {
        OnPropertyChanged(nameof(CanContinueComparison));
        UpdateComparisonColumns();
    }

    [RelayCommand]
    private void Compare()
    {
        var selected = SelectedProducts;
        if (validation.Comparison(selected) is not null)
        {
            return;
        }

        _comparedProducts = selected;
        _comparedType = selected[0].Type;
        var rows = selected.Select(p => new ProductRowViewModel(p, Us)).ToList();
        for (var i = 0; i < ComparisonHeaders.Length; i++)
        {
            ComparisonHeaders[i].Name = i < rows.Count ? rows[i].Name : string.Empty;
        }

        ComparisonRows.Clear();
        foreach (var (label, pick) in ComparisonFields(selected[0].Type))
        {
            var values = rows.Select(pick).ToList();
            ComparisonRows.Add(new ComparisonRow(
                label,
                Cell(rows, 0, pick),
                Cell(rows, 1, pick),
                Cell(rows, 2, pick),
                values.Distinct().Count() > 1));
        }

        ComparisonPage = 0;
        SelectedComparisonIndex = -1;
        UpdateComparisonColumns();
        IsComparisonOpen = true;
    }

    [RelayCommand]
    private void CloseComparison() => IsComparisonOpen = false;

    [RelayCommand]
    private void SelectComparisonProduct(string? index)
    {
        if (int.TryParse(index, out var position) && position < _comparedProducts.Count)
        {
            SelectedComparisonIndex = position;
        }
    }

    [RelayCommand]
    private void PageComparisonBack()
    {
        if (CanPageBack)
        {
            ComparisonPage = 0;
        }
    }

    [RelayCommand]
    private void PageComparisonForward()
    {
        if (ShowComparisonPager && CanPageForward)
        {
            ComparisonPage = 1;
        }
    }

    [RelayCommand]
    private Task ContinueComparisonAsync()
    {
        if (!CanContinueComparison)
        {
            return Task.CompletedTask;
        }

        _pendingProductId = _comparedProducts[SelectedComparisonIndex].Id;
        IsComparisonOpen = false;
        return navigation.GoToAsync(Routes.OpenChoose);
    }

    /// <summary>On mobile, the comparison columns are the two products shown by the pager; on desktop all products are shown.</summary>
    private void UpdateComparisonColumns()
    {
        for (var i = 0; i < ComparisonHeaders.Length; i++)
        {
            var header = ComparisonHeaders[i];
            header.IsVisible = i < _comparedProducts.Count
                && (IsDesktop || (i >= ComparisonPage && i <= ComparisonPage + 1));
            header.IsSelected = i == SelectedComparisonIndex;
        }

        OnPropertyChanged(nameof(ShowComparisonPager));
        OnPropertyChanged(nameof(CanPageBack));
        OnPropertyChanged(nameof(CanPageForward));
        OnPropertyChanged(nameof(ComparisonPageText));
        OnPropertyChanged(nameof(ComparisonTitle));
        OnPropertyChanged(nameof(ComparisonHint));
    }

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

    /// <summary>Mobile product band tap: opens the details sheet for the product.</summary>
    [RelayCommand]
    private void OpenDetails(string? productId)
    {
        DetailsRow = Products.FirstOrDefault(p => p.Product.Id == productId);
        IsDetailsSheetOpen = DetailsRow is not null;
    }

    [RelayCommand]
    private void CloseDetails() => IsDetailsSheetOpen = false;

    [RelayCommand]
    private Task OpenDetailsProductAsync()
    {
        if (DetailsRow is null)
        {
            return Task.CompletedTask;
        }

        _pendingProductId = DetailsRow.Product.Id;
        IsDetailsSheetOpen = false;
        return navigation.GoToAsync(Routes.OpenChoose);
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
            _ = ShowSelectionMessageAsync("You can compare up to 3 products.");
            return;
        }

        SelectionMessage = null;
        UpdateSelectionState();
    }

    // Returns a Task, not async void, so an exception is observable and reaches the app's unobserved-task log.
    private async Task ShowSelectionMessageAsync(string message)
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

        // R10.5: the comparison count is announced when it changes.
        if (selected.Count > 0)
        {
            SemanticScreenReader.Announce(SelectionStatus);
        }
    }
}

/// <summary>IsDifference: the compared products differ on this feature (design: those rows are emphasised).</summary>
public sealed record ComparisonRow(string Feature, string First, string Second, string Third, bool IsDifference);

public sealed partial class ComparisonHeader : ObservableObject
{
    [ObservableProperty]
    private string _name = string.Empty;

    [ObservableProperty]
    private bool _isVisible;

    [ObservableProperty]
    private bool _isSelected;
}

public sealed partial class ProductRowViewModel(DepositProduct product, CultureInfo culture) : ObservableObject
{
    public DepositProduct Product { get; } = product;

    [ObservableProperty]
    private bool _isSelected;

    [ObservableProperty]
    private bool _isExpanded;

    public string Name => Product.Name;
    public string Purpose => Product.Purpose;
    public string Icon => Product.Type == DepositType.Fixed ? Icons.LockClock : Icons.Autorenew;
    public string RateText => $"{(Product.Rate * 100m):0.00}% p.a.";
    public string TenureText => Product.HasTenureRange
        ? $"{Product.TenureMonths.Min()}–{Product.TenureMonths.Max()} Months"
        : $"{Product.DefaultTenureMonths} Months";
    public string MinAmountText => Product.MinAmount.ToString("$#,##0", culture);
    public string MinimumLabelText => $"Min: {MinAmountText}";
    public string Liquidity => Product.Liquidity;
    public string InterestPayout => Product.InterestPayout;
    public string EarlyClosureText => $"{(Product.EarlyClosureReduction * 100m):0.00}% p.a.";

    public string RateRangeText => Product.RateMin == Product.RateMax
        ? $"{(Product.RateMin * 100m):0.00}% p.a."
        : $"{(Product.RateMin * 100m):0.00}% – {(Product.RateMax * 100m):0.00}% p.a.";

    /// <summary>Mobile details sheet rows (design): the rate and tenure are in the panel above them.</summary>
    public IReadOnlyList<SummaryRow> SheetRows
    {
        get
        {
            if (Product.Type == DepositType.Fixed)
            {
                return
                [
                    new("Minimum Opening Amount", MinAmountText),
                    new("Contribution Method", Product.ContributionMethod),
                    new("Liquidity", Product.Liquidity),
                    new("Interest Payout", Product.InterestPayout),
                    new("Early-Closure Adjustment", EarlyClosureText),
                    new("Automatic Renewal", Product.AutomaticRenewal),
                ];
            }

            return
            [
                new("Minimum Monthly Contribution", MinAmountText),
                new("Contribution Frequency", Product.ContributionFrequency),
                new("Contribution Flexibility", Product.ContributionFlexibility),
                new("Liquidity", Product.Liquidity),
                new("Early-Closure Adjustment", EarlyClosureText),
                new("Auto-Debit", Product.AutoDebit),
            ];
        }
    }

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
