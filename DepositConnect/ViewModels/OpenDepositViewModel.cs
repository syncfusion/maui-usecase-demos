using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DepositConnect.Models;
using DepositConnect.Services;

namespace DepositConnect.ViewModels;

public sealed partial class OpenDepositViewModel(
    IDepositDataService dataService,
    INavigationService navigation) : ObservableObject
{
    private static readonly CultureInfo Us = CultureInfo.GetCultureInfo("en-US");
    private IReadOnlyList<DepositProduct> _allProducts = [];

    [ObservableProperty]
    public partial int TypeIndex { get; set; }

    [ObservableProperty]
    public partial DepositProduct? SelectedProduct { get; set; }

    [ObservableProperty]
    public partial string? SelectedProductName { get; set; }

    [ObservableProperty]
    public partial string? SelectedProductRate { get; set; }

    [ObservableProperty]
    public partial string? SelectedProductTenure { get; set; }

    [ObservableProperty]
    public partial string? SelectedProductMinimum { get; set; }

    [ObservableProperty]
    public partial bool CanContinue { get; set; }

    public ObservableCollection<ProductRowViewModel> Products { get; } = [];

    public async Task InitializeAsync()
    {
        var result = await dataService.LoadAsync();
        if (result.Value is null)
        {
            return;
        }

        _allProducts = result.Value.Products;
        RebuildList();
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
        SelectedProductRate = row.RateText;
        SelectedProductTenure = row.TenureText;
        SelectedProductMinimum = row.MinAmountText;
        CanContinue = true;
    }

    [RelayCommand]
    private Task BackToHubAsync() => navigation.GoToAsync($"//{Routes.Hub}");

    [RelayCommand]
    private Task ContinueToPlannerAsync() =>
        CanContinue ? navigation.GoToAsync(Routes.OpenPlan) : Task.CompletedTask;

    private void RebuildList()
    {
        var type = TypeIndex == 0 ? DepositType.Fixed : DepositType.Recurring;
        Products.Clear();
        foreach (var product in _allProducts.Where(p => p.Type == type))
        {
            Products.Add(new ProductRowViewModel(product, Us));
        }

        CanContinue = false;
        if (Products.Count > 0)
        {
            SelectProduct(Products[0]);
        }
    }
}
