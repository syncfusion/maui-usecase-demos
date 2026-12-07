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
    IDepositDataService dataService,
    DepositPlannerViewModel planner,
    INavigationService navigation) : ObservableObject
{
    private static readonly CultureInfo Us = CultureInfo.GetCultureInfo("en-US");
    private IReadOnlyList<DepositProduct> _allProducts = [];

    [ObservableProperty]
    public partial int TypeIndex { get; set; }

    [ObservableProperty]
    public partial int ActiveStep { get; set; }

    public ObservableCollection<StepProgressBarItem> StepItems { get; } = FlowSteps.Create();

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
        SelectedProductRate = row.RateText;
        SelectedProductTenure = row.TenureText;
        SelectedProductMinimum = row.MinAmountText;
        CanContinue = true;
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
