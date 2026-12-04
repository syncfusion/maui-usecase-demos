using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DepositConnect.Models;
using DepositConnect.Services;

namespace DepositConnect.ViewModels;

public sealed partial class DepositHubViewModel(
    IDepositDataService dataService,
    IDepositSessionService session,
    INavigationService navigation,
    ISettingsService settings,
    IThemeService themeService) : ObservableObject
{
    private static readonly CultureInfo Us = CultureInfo.GetCultureInfo("en-US");

    private DepositData? _data;

    [ObservableProperty]
    public partial bool IsLoading { get; set; }

    [ObservableProperty]
    public partial bool HasError { get; set; }

    [ObservableProperty]
    public partial bool IsEmpty { get; set; }

    [ObservableProperty]
    public partial int SelectedTabIndex { get; set; }

    [ObservableProperty]
    public partial bool MaskBalances { get; set; }

    [ObservableProperty]
    public partial bool IsDarkTheme { get; set; }

    [ObservableProperty]
    public partial string? ExpandedDepositId { get; set; }

    public ObservableCollection<DepositRowViewModel> Deposits { get; } = [];

    public ObservableCollection<ShimmerRow> ShimmerRows { get; } = [new(), new(), new(), new(), new()];

    public DepositData? Data => _data;

    public async Task InitializeAsync()
    {
        session.Changed -= OnSessionChanged;
        session.Changed += OnSessionChanged;
        await LoadAsync();
    }

    [RelayCommand]
    private async Task RetryAsync() => await LoadAsync();

    public void LoadPreferences()
    {
        MaskBalances = settings.MaskBalances;
        IsDarkTheme = settings.Theme == AppThemeChoice.Dark;
    }

    [RelayCommand]
    private Task OpenNewDepositAsync() => navigation.GoToAsync(Routes.OpenChoose);

    [RelayCommand]
    private void ToggleBalances()
    {
        MaskBalances = !MaskBalances;
        settings.MaskBalances = MaskBalances;
    }

    [RelayCommand]
    private void ToggleTheme()
    {
        IsDarkTheme = !IsDarkTheme;
        var choice = IsDarkTheme ? AppThemeChoice.Dark : AppThemeChoice.Light;
        settings.Theme = choice;
        themeService.Apply(choice);
    }

    [RelayCommand]
    private Task OpenProfileAsync() => navigation.GoToAsync(Routes.Profile);

    [RelayCommand]
    private Task OpenSettingsAsync() => navigation.GoToAsync(Routes.Settings);

    [RelayCommand]
    private void ToggleDeposit(string? depositId)
    {
        ExpandedDepositId = ExpandedDepositId == depositId ? null : depositId;
    }

    partial void OnMaskBalancesChanged(bool value)
    {
        foreach (var row in Deposits)
        {
            row.MaskValues = value;
        }
    }

    partial void OnExpandedDepositIdChanged(string? value)
    {
        foreach (var row in Deposits)
        {
            row.IsExpanded = row.Deposit.Id == value;
        }
    }

    private async Task LoadAsync()
    {
        IsLoading = true;
        HasError = false;

        var result = await dataService.LoadAsync();
        IsLoading = false;

        if (!result.Succeeded || result.Value is null)
        {
            HasError = true;
            return;
        }

        _data = result.Value;
        session.Load(_data.Deposits);
        RebuildRows();
    }

    private void OnSessionChanged(object? sender, EventArgs e) => RebuildRows();

    private void RebuildRows()
    {
        Deposits.Clear();
        foreach (var deposit in session.Deposits)
        {
            Deposits.Add(new DepositRowViewModel(deposit, ActivitiesFor(deposit)) { MaskValues = MaskBalances });
        }

        IsEmpty = Deposits.Count == 0 && _data is not null;
    }

    private IReadOnlyList<DepositActivity> ActivitiesFor(ExistingDeposit deposit) =>
        _data?.Activities.Where(a => a.DepositId == deposit.Id).OrderByDescending(a => a.Date).Take(3).ToList()
        ?? [];
}

public sealed partial class DepositRowViewModel(ExistingDeposit deposit, IReadOnlyList<DepositActivity> recent) : ObservableObject
{
    public ExistingDeposit Deposit { get; } = deposit;

    public IReadOnlyList<DepositActivity> RecentActivity { get; } = recent;

    [ObservableProperty]
    public partial bool IsExpanded { get; set; }

    public string Name => Deposit.Name;

    public string MaskedReference => $"{Deposit.Type} {Deposit.MaskedReference}";

    public string Status => Deposit.Status;

    public string ValueLabel => Deposit.ValueLabel;

    [ObservableProperty]
    public partial bool MaskValues { get; set; }

    partial void OnMaskValuesChanged(bool value) => OnPropertyChanged(nameof(Value));

    public string Value => MaskValues ? "$••••••" : Deposit.Principal.ToString("$#,##0.00", CultureInfo.GetCultureInfo("en-US"));

    public string Rate => Deposit.Rate.ToString("0.00%", CultureInfo.GetCultureInfo("en-US")) + " p.a.";

    public string DateLabel => Deposit.DateLabel;

    public string Date => Deposit.Date.ToString("dd MMM yyyy", CultureInfo.GetCultureInfo("en-US"));
}

public sealed class ShimmerRow { }
