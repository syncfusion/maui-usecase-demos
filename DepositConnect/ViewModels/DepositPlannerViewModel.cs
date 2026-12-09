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
    ISettingsService settings,
    INavigationService navigation,
    TimeProvider timeProvider) : ObservableObject
{
    private static readonly CultureInfo Us = CultureInfo.GetCultureInfo("en-US");

    /// <summary>Popup open/close time: 200 ms, or 0 when Reduce Motion is on (R8.4).</summary>
    public double PopupDuration => settings.IsMotionReduced ? 0 : 200;

    public void RefreshMotion() => OnPropertyChanged(nameof(PopupDuration));

    private DepositProduct _product = new();
    private bool _hasEdited;

    [ObservableProperty]
    private FundingAccount? _selectedAccount;

    [ObservableProperty]
    private decimal _amount;

    [ObservableProperty]
    private int _tenureMonths;

    [ObservableProperty]
    private DateOnly _startDate;

    [ObservableProperty]
    private string _depositName = "";

    [ObservableProperty]
    private string? _amountError;

    [ObservableProperty]
    private string? _accountError;

    [ObservableProperty]
    private string? _dateError;

    [ObservableProperty]
    private string? _nameError;

    [ObservableProperty]
    private bool _isValid;

    [ObservableProperty]
    private bool _isTermsAccepted;

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private string _maturityValueText = "$0.00";

    [ObservableProperty]
    private string _estimatedInterestText = "$0.00";

    [ObservableProperty]
    private string _maturityDateText = "";

    [ObservableProperty]
    private string _remainingAfterText = "$0.00";

    [ObservableProperty]
    private string _totalPrincipalText = "$0.00";

    public ObservableCollection<FundingAccount> Accounts { get; } = [];

    public ObservableCollection<SummaryRow> CalculationRows { get; } = [];

    public DateOnly Today => DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);

    [ObservableProperty]
    private bool _isReviewOpen;

    [ObservableProperty]
    private int _activeStep = 1;

    public ObservableCollection<Syncfusion.Maui.ProgressBar.StepProgressBarItem> StepItems { get; } = Controls.FlowSteps.Create();

    [ObservableProperty]
    private ExistingDeposit? _createdDeposit;

    [ObservableProperty]
    private bool _isPreviewExpanded;

    [ObservableProperty]
    private bool _isDatePickerOpen;

    [ObservableProperty]
    private DateOnly _pendingStartDate;

    public DateTime PendingStartDateValue
    {
        get => PendingStartDate.ToDateTime(TimeOnly.MinValue);
        set => PendingStartDate = DateOnly.FromDateTime(value);
    }

    public string StartDateText => StartDate.ToString("dd MMM yyyy", Us);

    public string PendingStartDateText => PendingStartDate.ToString("dd MMM yyyy", Us);

    public string MinStartDateText => $"Minimum date: {Today:dd MMM yyyy}";

    private bool _amountCleared;

    /// <summary>
    /// The amount entry's value, two-way. Typing sets the amount as typed and recalculates at once; the entry is
    /// null while empty, and validation then reports the minimum (spec: numeric entry cleared).
    /// </summary>
    public double? AmountInput
    {
        get => _amountCleared ? null : (double)Amount;
        set
        {
            _amountCleared = value is null;
            _hasEdited = true;
            var next = value is null ? 0m : Math.Round((decimal)value.Value, 2);
            if (next == Amount)
            {
                Recompute();
            }
            else
            {
                Amount = next;
            }
        }
    }

    /// <summary>Upper limit of the entry (spec: Fixed 0.00 to 1,000,000.00; Recurring 0.00 to 10,000.00). Product rules are validated separately.</summary>
    public double AmountEntryMaximum => _product.Type == DepositType.Fixed ? 1_000_000d : 10_000d;

    public string AmountHelperText
    {
        get
        {
            var minimum = _product.MinAmount.ToString("$#,##0", Us);
            if (_product.Type == DepositType.Recurring)
            {
                return $"Enter a monthly contribution between {minimum} and {DepositValidationService.MaxContribution.ToString("$#,##0", Us)}.";
            }

            return SelectedAccount is null
                ? $"Enter an amount of at least {minimum}."
                : $"Enter an exact amount from {minimum} up to {SelectedAccount.Balance.ToString("$#,##0.00", Us)}.";
        }
    }

    public IReadOnlyList<int> TenureOptions => _product.TenureMonths;

    public bool HasTenureChoice => _product.HasTenureRange;

    public DateTime MinStartDate => Today.ToDateTime(TimeOnly.MinValue);

    public DateTime MaxStartDate => Today.AddDays(DepositValidationService.MaxStartDaysAhead).ToDateTime(TimeOnly.MinValue);

    public bool CanCreate => validation.CanCreateDeposit(IsValid, IsTermsAccepted, IsBusy);

    /// <summary>
    /// Android back: closes the date picker or review first. Back is ignored while a deposit is being created.
    /// Returns false when the page should handle back.
    /// </summary>
    public bool HandleBackPressed()
    {
        if (IsDatePickerOpen)
        {
            IsDatePickerOpen = false;
            return true;
        }

        if (IsReviewOpen)
        {
            if (!IsBusy)
            {
                CloseReview();
            }

            return true;
        }

        return false;
    }

    public string CheckIcon => Icons.CheckCircle;

    public string CreatedTitle => CreatedDeposit?.Type == DepositType.Recurring ? "Recurring Deposit Created" : "Fixed Deposit Created";

    public string CreatedTypeText => CreatedDeposit?.Type == DepositType.Recurring ? "Recurring Deposit" : "Fixed Deposit";

    public string CreatedRateText => CreatedDeposit is null ? string.Empty : $"{CreatedDeposit.Rate * 100m:0.00}% p.a.";

    // Named notifications only: notifying with string.Empty re-reads every binding on the page, including the entry and the form.
    partial void OnCreatedDepositChanged(ExistingDeposit? value)
    {
        OnPropertyChanged(nameof(CreatedTitle));
        OnPropertyChanged(nameof(CreatedTypeText));
        OnPropertyChanged(nameof(CreatedRateText));
    }

    partial void OnIsValidChanged(bool value) => OnPropertyChanged(nameof(CanCreate));

    partial void OnIsTermsAcceptedChanged(bool value) => OnPropertyChanged(nameof(CanCreate));

    partial void OnIsBusyChanged(bool value) => OnPropertyChanged(nameof(CanCreate));

    public string ProductName => _product.Name;

    public string DefaultDepositNamePlaceholder => $"{_product.Name} - {StartDate.ToString("MMM yyyy", Us)}";

    public string ProductRateText => $"{(_product.Rate * 100m):0.00}% p.a.";

    public string ProductMinimumText => _product.MinAmount.ToString("$#,##0", Us);

    public string ProductMinimumLabel => _product.Type == DepositType.Fixed ? "Minimum Opening Amount" : "Minimum Monthly Contribution";

    public string ProductTypeText => _product.Type == DepositType.Fixed ? "Fixed Deposit" : "Recurring Deposit";

    public string ReviewTitle => _product.Type == DepositType.Fixed ? "Review & Create Fixed Deposit" : "Review & Create Recurring Deposit";

    public string ReviewCreateText => _product.Type == DepositType.Fixed ? "Create Fixed Deposit" : "Create Recurring Deposit";

    public string ReviewAmountLabel => _product.Type == DepositType.Fixed ? "Principal" : "Monthly Contribution";

    public string ReviewDebitLabel => _product.Type == DepositType.Fixed ? "Deposit Debit" : "First Contribution Debit";

    public string ReviewDebitText => $"−{Amount.ToString("$#,##0.00", Us)}";

    public string ReviewFundingBeforeText => SelectedAccount is null ? string.Empty : SelectedAccount.Balance.ToString("$#,##0.00", Us);

    public string ReviewContextText => $"{Amount.ToString("$#,##0.00", Us)} · {ProductRateText}";

    /// <summary>Deposit name as it will be stored: the typed name, or the product name and start month when blank.</summary>
    public string ReviewDepositName => string.IsNullOrWhiteSpace(DepositName)
        ? $"{_product.Name} - {StartDate.ToString("MMM yyyy", Us)}"
        : DepositName.Trim();

    /// <summary>Mobile review footer uses "Create Deposit" (R7.3). The desktop footer uses the type-specific label.</summary>
    public string MobileCreateText => "Create Deposit";

    /// <summary>Review body is capped at 480 dp in the desktop popup; the mobile sheet uses the full height.</summary>
    public double ReviewBodyMaxHeight => IsDesktop ? 480 : double.PositiveInfinity;

    public string AmountLabel => _product.Type == DepositType.Fixed ? "Amount" : "Monthly Contribution";

    /// <summary>Recurring deposits show Contribution Frequency and Total Principal; Fixed deposits do not.</summary>
    public bool IsRecurring => _product.Type == DepositType.Recurring;

    public string ContributionFrequencyText => string.IsNullOrWhiteSpace(_product.ContributionFrequency) ? "Monthly" : _product.ContributionFrequency;

    /// <summary>Design: "Fixed Tenure" when the product has one tenure, "Tenure" when the user picks it.</summary>
    public string TenureFieldLabel => HasTenureChoice ? "Tenure" : "Fixed Tenure";

    public string PreviewBeforeLabel => _product.Type == DepositType.Fixed ? "Available Before" : "Funding Balance Before";

    public string PreviewAfterLabel => _product.Type == DepositType.Fixed ? "Remaining After Opening" : "Funding Balance After First Contribution";

    public string AvailableBalanceText => SelectedAccount is null ? "" : $"Available Balance: {SelectedAccount.Balance.ToString("$#,##0.00", Us)}";

    /// <summary>Certificate header and identity block (design: "Status: Draft", "Fixed Deposit · Secure 12", "•••• NEW").</summary>
    public string PreviewStatusText => "Status: Draft";
    public string PreviewIdentityText => $"{ProductTypeText} · {ProductName}";
    public string PreviewMaskedReference => "•••• NEW";
    public string PreviewAvailableBeforeText => SelectedAccount is null ? "" : SelectedAccount.Balance.ToString("$#,##0.00", Us);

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

        // The funding accounts are the same session list every time. Clearing and refilling it while the account
        // box is on screen makes the box reset its selection, so the list is rebuilt only when it really differs.
        if (!Accounts.SequenceEqual(session.FundingAccounts))
        {
            Accounts.Clear();
            foreach (var account in session.FundingAccounts)
            {
                Accounts.Add(account);
            }
        }

        SelectedAccount = Accounts.FirstOrDefault();
        TenureMonths = product.DefaultTenureMonths;
        StartDate = Today;
        DepositName = string.Empty;
        IsTermsAccepted = false;
        _amountCleared = false;
        Amount = product.Type == DepositType.Fixed
            ? Math.Max(product.MinAmount, Math.Min(10000m, SelectedAccount?.Balance ?? 10000m))
            : Math.Clamp(700m, product.MinAmount, 5000m);
        _hasEdited = false;
        ActiveStep = 1;
        Recompute();
        NotifyProductDependent();
    }

    partial void OnAmountChanged(decimal value)
    {
        _hasEdited = true;
        OnPropertyChanged(nameof(AmountInput));
        OnPropertyChanged(nameof(ReviewDebitText));
        OnPropertyChanged(nameof(ReviewContextText));
        Recompute();
    }

    private FundingAccount? _lastAccount;

    partial void OnSelectedAccountChanged(FundingAccount? value)
    {
        // The account box is required and cannot be cleared by the user. A null written back by the control while
        // the account is still in the list is the box resetting itself (items refreshed, layout rebuilt), not a
        // choice, so the account is restored instead of showing "Funding account is required".
        if (value is null && _lastAccount is not null && Accounts.Contains(_lastAccount))
        {
            SelectedAccount = _lastAccount;
            return;
        }

        _lastAccount = value;
        _hasEdited = true;
        OnPropertyChanged(nameof(AmountHelperText));
        OnPropertyChanged(nameof(AvailableBalanceText));
        OnPropertyChanged(nameof(PreviewAvailableBeforeText));
        OnPropertyChanged(nameof(ReviewFundingBeforeText));
        Recompute();
    }

    /// <summary>
    /// Raises every product-dependent binding after the product changes. Named properties only: a blanket
    /// notification re-reads every binding on the page, including the entry and the form inputs.
    /// </summary>
    private void NotifyProductDependent()
    {
        OnPropertyChanged(nameof(ProductName));
        OnPropertyChanged(nameof(ProductTypeText));
        OnPropertyChanged(nameof(ProductRateText));
        OnPropertyChanged(nameof(ProductMinimumText));
        OnPropertyChanged(nameof(ProductMinimumLabel));
        OnPropertyChanged(nameof(ReviewTitle));
        OnPropertyChanged(nameof(ReviewCreateText));
        OnPropertyChanged(nameof(ReviewAmountLabel));
        OnPropertyChanged(nameof(ReviewDebitLabel));
        OnPropertyChanged(nameof(ReviewContextText));
        OnPropertyChanged(nameof(ReviewDebitText));
        OnPropertyChanged(nameof(AmountLabel));
        OnPropertyChanged(nameof(IsRecurring));
        OnPropertyChanged(nameof(ContributionFrequencyText));
        OnPropertyChanged(nameof(TenureFieldLabel));
        OnPropertyChanged(nameof(PreviewBeforeLabel));
        OnPropertyChanged(nameof(PreviewAfterLabel));
        OnPropertyChanged(nameof(AmountEntryMaximum));
        OnPropertyChanged(nameof(AmountHelperText));
        OnPropertyChanged(nameof(AmountInput));
        OnPropertyChanged(nameof(DefaultDepositNamePlaceholder));
        OnPropertyChanged(nameof(PreviewIdentityText));
        OnPropertyChanged(nameof(TenureOptions));
        OnPropertyChanged(nameof(HasTenureChoice));
        OnPropertyChanged(nameof(TenureMonths));
        OnPropertyChanged(nameof(HasProduct));
        OnPropertyChanged(nameof(CurrentProduct));
    }

    partial void OnTenureMonthsChanged(int value) => Recompute();

    partial void OnStartDateChanged(DateOnly value)
    {
        _hasEdited = true;
        OnPropertyChanged(nameof(StartDateText));
        OnPropertyChanged(nameof(DefaultDepositNamePlaceholder));
        Recompute();
    }

    partial void OnPendingStartDateChanged(DateOnly value)
    {
        OnPropertyChanged(nameof(PendingStartDateValue));
        OnPropertyChanged(nameof(PendingStartDateText));
    }

    [ObservableProperty]
    private bool _isDesktop = true;

    public bool IsMobile => !IsDesktop;

    public void SetLayout(bool isDesktop) => IsDesktop = isDesktop;

    /// <summary>Mobile collapsed bar text (spec R6.5): the preview is collapsed by default.</summary>
    public string PreviewSummaryText => $"Deposit Certificate Preview · Projected Maturity: {MaturityValueText}";

    public string PreviewToggleIcon => IsPreviewExpanded ? Controls.Icons.ExpandLess : Controls.Icons.ExpandMore;

    partial void OnMaturityValueTextChanged(string value) => OnPropertyChanged(nameof(PreviewSummaryText));

    partial void OnIsPreviewExpandedChanged(bool value) => OnPropertyChanged(nameof(PreviewToggleIcon));

    [RelayCommand]
    private void TogglePreview() => IsPreviewExpanded = !IsPreviewExpanded;

    partial void OnIsDesktopChanged(bool value)
    {
        OnPropertyChanged(nameof(IsMobile));
        OnPropertyChanged(nameof(ReviewBodyMaxHeight));
        FlowSteps.ApplyLabels(StepItems, !value);
        RaisePresentation();
    }

    partial void OnIsReviewOpenChanged(bool value) => RaisePresentation();

    partial void OnIsDatePickerOpenChanged(bool value) => RaisePresentation();

    /// <summary>
    /// Review and the start date picker are popups on desktop and bottom sheets on mobile.
    /// </summary>
    public bool IsReviewDesktopOpen => IsReviewOpen && IsDesktop;

    public bool IsReviewSheetOpen => IsReviewOpen && IsMobile;

    public bool IsDatePickerDesktopOpen => IsDatePickerOpen && IsDesktop;

    public bool IsDatePickerSheetOpen => IsDatePickerOpen && IsMobile;

    private void RaisePresentation()
    {
        OnPropertyChanged(nameof(IsReviewDesktopOpen));
        OnPropertyChanged(nameof(IsReviewSheetOpen));
        OnPropertyChanged(nameof(IsDatePickerDesktopOpen));
        OnPropertyChanged(nameof(IsDatePickerSheetOpen));
    }

    [RelayCommand]
    private void OpenDatePicker()
    {
        PendingStartDate = StartDate;
        IsDatePickerOpen = true;
    }

    [RelayCommand]
    private void CancelDatePicker() => IsDatePickerOpen = false;

    [RelayCommand]
    private void ApplyDate()
    {
        StartDate = PendingStartDate;
        IsDatePickerOpen = false;
    }

    partial void OnDepositNameChanged(string value)
    {
        _hasEdited = true;
        NameError = validation.DepositName(value);
    }

    [RelayCommand]
    private Task BackToChooseAsync()
    {
        CloseOpenPopups();
        return navigation.GoToAsync(Routes.OpenChoose);
    }

    [RelayCommand]
    private Task ChangeProductAsync()
    {
        CloseOpenPopups();
        return navigation.GoToAsync(Routes.OpenChoose);
    }

    /// <summary>Popups are part of this page. Leaving the page closes them, so the singleton's flags never reopen them on the next visit.</summary>
    private void CloseOpenPopups()
    {
        CancelDatePicker();
        CloseReview();
    }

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
        if (IsBusy)
        {
            return;
        }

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
            var plan = new DepositPlan(_product, SelectedAccount!, Amount, TenureMonths, StartDate, ReviewDepositName);
            CreatedDeposit = session.CreateDeposit(plan);
            ActiveStep = 2;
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
        TotalPrincipalText = result.TotalPrincipal.ToString("$#,##0.00", Us);
        MaturityDateText = StartDate.AddMonths(TenureMonths).ToString("dd MMM yyyy", Us);
        RemainingAfterText = (SelectedAccount.Balance - Amount).ToString("$#,##0.00", Us);

        CalculationRows.Clear();
        var isFixed = _product.Type == DepositType.Fixed;
        CalculationRows.Add(new SummaryRow(isFixed ? "Principal" : "Total Principal", result.TotalPrincipal.ToString("$#,##0.00", Us)));
        CalculationRows.Add(new SummaryRow("Interest Earned", result.Interest.ToString("$#,##0.00", Us)));
        CalculationRows.Add(new SummaryRow("Tenure", $"{TenureMonths} months"));
        CalculationRows.Add(new SummaryRow("Compounding", "Quarterly, nominal annual rate"));
        CalculationRows.Add(new SummaryRow("Formula", isFixed
            ? "P × (1 + r/4)^(4 × months / 12)"
            : "R × ((1 + r/4)^n − 1) / (1 − (1 + r/4)^(−1/3)), n = months / 3"));
    }
}
