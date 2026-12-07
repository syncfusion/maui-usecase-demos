using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DepositConnect.Controls;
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

    [ObservableProperty]
    public partial bool IsReviewOpen { get; set; }

    [ObservableProperty]
    public partial int ActiveStep { get; set; } = 1;

    public ObservableCollection<Syncfusion.Maui.ProgressBar.StepProgressBarItem> StepItems { get; } = Controls.FlowSteps.Create();

    [ObservableProperty]
    public partial ExistingDeposit? CreatedDeposit { get; set; }

    public DateTime StartDateValue
    {
        get => StartDate.ToDateTime(TimeOnly.MinValue);
        set
        {
            StartDate = DateOnly.FromDateTime(value);
            OnPropertyChanged();
        }
    }

    public double AmountSlider
    {
        get => (double)Amount;
        set
        {
            Amount = Math.Round((decimal)value, 0);
            OnPropertyChanged();
        }
    }

    public double SliderMinimum => (double)_product.MinAmount;

    public double SliderMaximum
    {
        get
        {
            if (SelectedAccount is null)
            {
                return SliderMinimum;
            }

            return _product.Type == DepositType.Fixed
                ? (double)Math.Max(_product.MinAmount, Math.Floor(SelectedAccount.Balance / 1000m) * 1000m)
                : (double)Math.Max(_product.MinAmount, 5000m);
        }
    }

    public double SliderStep => _product.Type == DepositType.Fixed ? 1000 : 100;

    public IReadOnlyList<int> TenureOptions => _product.TenureMonths;

    public bool HasTenureChoice => _product.HasTenureRange;

    public DateTime MinStartDate => Today.ToDateTime(TimeOnly.MinValue);

    public DateTime MaxStartDate => Today.AddDays(DepositValidationService.MaxStartDaysAhead).ToDateTime(TimeOnly.MinValue);

    public bool CanCreate => IsValid && IsTermsAccepted && !IsBusy;

    public string CheckIcon => Icons.CheckCircle;

    public string CreatedTitle => CreatedDeposit?.Type == DepositType.Recurring ? "Recurring Deposit Created" : "Fixed Deposit Created";

    public string CreatedTypeText => CreatedDeposit?.Type == DepositType.Recurring ? "Recurring Deposit" : "Fixed Deposit";

    public string CreatedRateText => CreatedDeposit is null ? string.Empty : $"{CreatedDeposit.Rate * 100m:0.00}% p.a.";

    partial void OnCreatedDepositChanged(ExistingDeposit? value) => OnPropertyChanged(string.Empty);

    partial void OnIsValidChanged(bool value) => OnPropertyChanged(nameof(CanCreate));

    partial void OnIsTermsAcceptedChanged(bool value) => OnPropertyChanged(nameof(CanCreate));

    partial void OnIsBusyChanged(bool value) => OnPropertyChanged(nameof(CanCreate));

    public string ProductName => _product.Name;

    public string DefaultDepositNamePlaceholder => $"{_product.Name} - {StartDate.ToString("MMM yyyy", Us)}";

    public string ProductRateText => $"{(_product.Rate * 100m):0.00}% p.a.";

    public string ProductTypeText => _product.Type == DepositType.Fixed ? "Fixed Deposit" : "Recurring Deposit";

    public string AmountLabel => _product.Type == DepositType.Fixed ? "Amount" : "Monthly Contribution";

    public string AvailableBalanceText => SelectedAccount is null ? "" : $"Available Balance: {SelectedAccount.Balance.ToString("$#,##0.00", Us)}";

    public void Reset()
    {
        _product = new DepositProduct();
        Accounts.Clear();
        SelectedAccount = null;
        CreatedDeposit = null;
        IsReviewOpen = false;
    }


    public bool HasProduct => _product.Id.Length > 0;

    public DepositProduct? CurrentProduct => HasProduct ? _product : null;

    public void SetProduct(DepositProduct product)
    {
        if (product.Id == _product.Id && HasProduct)
        {
            return;
        }

        _product = product;
        Accounts.Clear();
        foreach (var account in session.FundingAccounts)
        {
            Accounts.Add(account);
        }

        SelectedAccount = Accounts.FirstOrDefault();
        TenureMonths = product.DefaultTenureMonths;
        StartDate = Today;
        DepositName = string.Empty;
        IsTermsAccepted = false;
        Amount = product.Type == DepositType.Fixed
            ? Math.Max(product.MinAmount, Math.Min(10000m, SelectedAccount?.Balance ?? 10000m))
            : Math.Clamp(700m, product.MinAmount, 5000m);
        _hasEdited = false;
        ActiveStep = 1;
        Recompute();
        OnPropertyChanged(string.Empty);
    }

    partial void OnAmountChanged(decimal value)
    {
        _hasEdited = true;
        OnPropertyChanged(nameof(AmountSlider));
        Recompute();
    }

    partial void OnSelectedAccountChanged(FundingAccount? value)
    {
        _hasEdited = true;
        OnPropertyChanged(nameof(SliderMaximum));
        OnPropertyChanged(nameof(AvailableBalanceText));
        Recompute();
    }

    partial void OnTenureMonthsChanged(int value) => Recompute();

    partial void OnStartDateChanged(DateOnly value)
    {
        _hasEdited = true;
        OnPropertyChanged(nameof(StartDateValue));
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
    private Task ChangeProductAsync() => navigation.GoToAsync(Routes.OpenChoose);

    [RelayCommand]
    private void OpenReview()
    {
        if (IsValid)
        {
            IsTermsAccepted = false;
            IsReviewOpen = true;
        }
    }

    [RelayCommand]
    private Task ViewDepositsAsync() => navigation.GoToAsync($"//{Routes.Hub}");

    [RelayCommand]
    private Task OpenAnotherAsync()
    {
        Reset();
        return navigation.GoToAsync(Routes.OpenChoose);
    }

    [RelayCommand]
    private void CloseReview()
    {
        IsReviewOpen = false;
        IsTermsAccepted = false;
    }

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
            CreatedDeposit = session.CreateDeposit(plan);
            IsReviewOpen = false;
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
