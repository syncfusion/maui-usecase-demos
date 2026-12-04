using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DepositConnect.Models;
using DepositConnect.Services;

namespace DepositConnect.ViewModels;

public sealed partial class DepositPlannerViewModel(
    IDepositCalculationService calc,
    IDepositValidationService validation,
    IDepositSessionService session,
    INavigationService navigation,
    TimeProvider timeProvider) : ObservableObject
{
    private static readonly CultureInfo Us = CultureInfo.GetCultureInfo("en-US");

    private DepositProduct _product = new();
    private bool _hasEdited;

    [ObservableProperty]
    public partial FundingAccount? SelectedAccount { get; set; }

    [ObservableProperty]
    public partial decimal Amount { get; set; }

    [ObservableProperty]
    public partial int TenureMonths { get; set; }

    [ObservableProperty]
    public partial DateOnly StartDate { get; set; }

    [ObservableProperty]
    public partial string DepositName { get; set; } = "";

    [ObservableProperty]
    public partial string? AmountError { get; set; }

    [ObservableProperty]
    public partial string? AccountError { get; set; }

    [ObservableProperty]
    public partial string? DateError { get; set; }

    [ObservableProperty]
    public partial string? NameError { get; set; }

    [ObservableProperty]
    public partial bool IsValid { get; set; }

    [ObservableProperty]
    public partial bool IsTermsAccepted { get; set; }

    [ObservableProperty]
    public partial bool IsBusy { get; set; }

    [ObservableProperty]
    public partial string MaturityValueText { get; set; } = "$0.00";

    [ObservableProperty]
    public partial string EstimatedInterestText { get; set; } = "$0.00";

    [ObservableProperty]
    public partial string MaturityDateText { get; set; } = "";

    [ObservableProperty]
    public partial string RemainingAfterText { get; set; } = "$0.00";

    public ObservableCollection<FundingAccount> Accounts { get; } = [];

    public DateOnly Today => DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);

    public void Initialize(DepositProduct product, IEnumerable<FundingAccount> accounts)
    {
        _product = product;
        Accounts.Clear();
        foreach (var account in accounts)
        {
            Accounts.Add(account);
        }

        SelectedAccount = Accounts.FirstOrDefault();
        TenureMonths = product.DefaultTenureMonths;
        StartDate = Today;
        Amount = product.Type == DepositType.Fixed
            ? Math.Clamp(10000m, product.MinAmount, SelectedAccount?.Balance ?? 10000m)
            : Math.Clamp(700m, product.MinAmount, 5000m);
        _hasEdited = false;
        Recompute();
    }

    partial void OnAmountChanged(decimal value)
    {
        _hasEdited = true;
        Recompute();
    }

    partial void OnSelectedAccountChanged(FundingAccount? value)
    {
        _hasEdited = true;
        Recompute();
    }

    partial void OnTenureMonthsChanged(int value) => Recompute();

    partial void OnStartDateChanged(DateOnly value)
    {
        _hasEdited = true;
        Recompute();
    }

    partial void OnDepositNameChanged(string value)
    {
        _hasEdited = true;
        NameError = validation.DepositName(value);
    }

    [RelayCommand]
    private Task BackToChooseAsync() => navigation.GoToAsync(Routes.OpenChoose);

    [RelayCommand]
    private async Task CreateDepositAsync()
    {
        if (!IsValid || !IsTermsAccepted || IsBusy)
        {
            return;
        }

        IsBusy = true;
        try
        {
            await Task.Delay(400);
            var effectiveName = string.IsNullOrWhiteSpace(DepositName)
                ? $"{_product.Name} - {StartDate:MMM yyyy}"
                : DepositName.Trim();

            var plan = new DepositPlan(_product, SelectedAccount!, Amount, TenureMonths, StartDate, effectiveName);
            session.CreateDeposit(plan, effectiveName, Today);
            await navigation.GoToAsync(Routes.OpenCreated);
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void Recompute()
    {
        AccountError = _hasEdited ? validation.FundingAccount(SelectedAccount) : null;
        DateError = _hasEdited ? validation.StartDate(StartDate, Today) : null;

        string? amountErr = null;
        if (SelectedAccount is not null)
        {
            amountErr = _product.Type == DepositType.Fixed
                ? validation.Amount(_product, SelectedAccount, Amount)
                : validation.Contribution(_product, SelectedAccount, Amount);
        }

        AmountError = _hasEdited ? amountErr : null;

        IsValid = SelectedAccount is not null
            && amountErr is null
            && validation.StartDate(StartDate, Today) is null
            && validation.Tenure(_product, TenureMonths) is null
            && validation.DepositName(DepositName) is null;

        if (!IsValid || SelectedAccount is null)
        {
            return;
        }

        var result = _product.Type == DepositType.Fixed
            ? calc.Fixed(Amount, _product.Rate, TenureMonths)
            : calc.Recurring(Amount, _product.Rate, TenureMonths);

        MaturityValueText = result.Maturity.ToString("$#,##0.00", Us);
        EstimatedInterestText = result.Interest.ToString("$#,##0.00", Us);
        MaturityDateText = StartDate.AddMonths(TenureMonths).ToString("dd MMM yyyy", Us);
        RemainingAfterText = (SelectedAccount.Balance - Amount).ToString("$#,##0.00", Us);
    }
}
