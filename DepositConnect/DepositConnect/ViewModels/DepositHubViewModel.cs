using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DepositConnect.Controls;
using Microsoft.Maui.Graphics;
using DepositConnect.Models;
using DepositConnect.Services;
using Microsoft.Extensions.Logging;

namespace DepositConnect.ViewModels;

public enum ActiveModal
{
    None,
    Activity,
    Rename,
    Closure
}

public sealed partial class DepositHubViewModel(
    IDepositDataService dataService,
    IDepositSessionService session,
    IDepositCalculationService calc,
    IDepositValidationService validation,
    INavigationService navigation,
    ISettingsService settings,
    IThemeService themeService,
    TimeProvider timeProvider,
    IStatementExportService statements,
    ExploreProductsViewModel explore,
    ILogger<DepositHubViewModel> logger) : ObservableObject
{
    private static readonly CultureInfo Us = CultureInfo.GetCultureInfo("en-US");
    private static readonly string[] RangeLabels = ["Last 30 Days", "Last 90 Days", "Year to Date", "All Time"];
    private static readonly DateOnly[] RangeStarts =
    [
        new(2026, 11, 2),
        new(2026, 9, 2),
        new(2026, 1, 1),
        DateOnly.MinValue
    ];

    private DepositData? _data;
    /// <summary>Identifies the banner on screen, so a timer from an earlier banner cannot dismiss a newer one.</summary>
    private int _bannerId;
    private decimal _closureSettlement;
    private readonly List<DepositActivity> _activityRecords = [];

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private bool _hasError;

    [ObservableProperty]
    private bool _isEmpty;

    [ObservableProperty]
    private int _selectedTabIndex;

    [ObservableProperty]
    private string? _expandedDepositId;

    /// <summary>The deposit shown in the mobile details sheet; null when the sheet is closed.</summary>
    [ObservableProperty]
    private DepositRowViewModel? _detailsRow;

    [ObservableProperty]
    private bool _maskBalances;

    [ObservableProperty]
    private bool _isDarkTheme;

    [ObservableProperty]
    private bool _isDesktop = true;

    [ObservableProperty]
    private ActiveModal _modal;

    [ObservableProperty]
    private string? _bannerText;

    [ObservableProperty]
    private bool _isBannerVisible;

    [ObservableProperty]
    private string? _activityDepositTitle;

    [ObservableProperty]
    private string? _activityDepositSubtitle;

    [ObservableProperty]
    private int _activityRangeIndex;

    [ObservableProperty]
    private int _activityTypeIndex;

    [ObservableProperty]
    private bool _hasActivityRows;

    [ObservableProperty]
    private string? _renameText;

    [ObservableProperty]
    private string? _renameError;

    [ObservableProperty]
    private string? _closureTitle;

    [ObservableProperty]
    private string? _closureActionLabel;

    [ObservableProperty]
    private string? _closureSettlementText;

    [ObservableProperty]
    private bool _isClosureAcknowledged;

    [ObservableProperty]
    private bool _canSubmitClosure;

    public ExistingDeposit? ModalDeposit { get; private set; }

    public ObservableCollection<DepositRowViewModel> Deposits { get; } = [];

    public ObservableCollection<ShimmerRow> ShimmerRows { get; } = [new(), new(), new(), new(), new()];

    public ObservableCollection<string> ActivityTypes { get; } = [];

    public ObservableCollection<ActivityRowViewModel> ActivityRows { get; } = [];

    public ObservableCollection<SummaryRow> ClosureRows { get; } = [];

    private readonly List<(string Label, decimal? Amount, string? Text)> _closureLines = [];

    public ExploreProductsViewModel Explore => explore;

    public bool IsLoaded => !IsLoading && !HasError && !IsEmpty;

    public string[] DateRangeLabels => RangeLabels;

    public bool IsModalOpen => Modal != ActiveModal.None;

    public async Task InitializeAsync()
    {
        session.Changed -= OnSessionChanged;
        session.Changed += OnSessionChanged;
        explore.PropertyChanged -= OnExplorePropertyChanged;
        explore.PropertyChanged += OnExplorePropertyChanged;
        await LoadAsync();
    }

    public void LoadPreferences()
    {
        MaskBalances = settings.MaskBalances;
        themeService.ActiveThemeChanged -= OnActiveThemeChanged;
        themeService.ActiveThemeChanged += OnActiveThemeChanged;
        IsDarkTheme = themeService.IsDarkActive;
        OnPropertyChanged(nameof(PopupDuration));
        OnPropertyChanged(nameof(TabTransitionDuration));
        foreach (var row in Deposits)
        {
            row.ExpandDuration = Motion(220);
        }
    }

    /// <summary>Popup open/close time: 200 ms, or 0 when Reduce Motion is on (R8.4).</summary>
    public double PopupDuration => Motion(200);

    /// <summary>Tab switch time: 180 ms, or 0 when Reduce Motion is on (R4.1, R8.4).</summary>
    public double TabTransitionDuration => Motion(180);

    private double Motion(int milliseconds) => settings.IsMotionReduced ? 0 : milliseconds;

    public void SetLayout(bool isDesktop) => IsDesktop = isDesktop;

    public bool IsMobile => !IsDesktop;

    partial void OnIsLoadingChanged(bool value) => OnPropertyChanged(nameof(IsLoaded));

    partial void OnHasErrorChanged(bool value) => OnPropertyChanged(nameof(IsLoaded));

    partial void OnIsEmptyChanged(bool value) => OnPropertyChanged(nameof(IsLoaded));

    partial void OnIsDesktopChanged(bool value)
    {
        OnPropertyChanged(nameof(IsMobile));
        OnPropertyChanged(nameof(ShowNewDepositButton));
        explore.SetLayout(value);
        if (value)
        {
            DetailsRow = null;
        }

        RaiseModalPresentation();
    }

    partial void OnDetailsRowChanged(DepositRowViewModel? value) => RaiseModalPresentation();

    public bool IsDetailsSheetOpen => DetailsRow is not null && IsMobile;

    partial void OnSelectedTabIndexChanged(int value) => OnPropertyChanged(nameof(ShowNewDepositButton));

    /// <summary>The mobile floating button is hidden on Explore Products, where the sticky action bar sits at the bottom.</summary>
    public bool ShowNewDepositButton => IsMobile && SelectedTabIndex == 0;

    /// <summary>
    /// Each modal is shown as a popup on desktop and as a bottom sheet on mobile. Only one of the two is open at a time.
    /// </summary>
    public bool IsActivityDesktopOpen => IsActivityOpen && IsDesktop;

    public bool IsActivitySheetOpen => IsActivityOpen && IsMobile;

    public bool IsRenameDesktopOpen => IsRenameOpen && IsDesktop;

    public bool IsRenameSheetOpen => IsRenameOpen && IsMobile;

    public bool IsClosureDesktopOpen => IsClosureOpen && IsDesktop;

    public bool IsClosureSheetOpen => IsClosureOpen && IsMobile;

    public bool IsComparisonDesktopOpen => Explore.IsComparisonOpen && IsDesktop;

    public bool IsComparisonSheetOpen => Explore.IsComparisonOpen && IsMobile;

    private void RaiseModalPresentation()
    {
        OnPropertyChanged(nameof(IsActivityDesktopOpen));
        OnPropertyChanged(nameof(IsActivitySheetOpen));
        OnPropertyChanged(nameof(IsRenameDesktopOpen));
        OnPropertyChanged(nameof(IsRenameSheetOpen));
        OnPropertyChanged(nameof(IsClosureDesktopOpen));
        OnPropertyChanged(nameof(IsClosureSheetOpen));
        OnPropertyChanged(nameof(IsComparisonDesktopOpen));
        OnPropertyChanged(nameof(IsComparisonSheetOpen));
        OnPropertyChanged(nameof(IsDetailsSheetOpen));
    }

    private void OnExplorePropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(ExploreProductsViewModel.IsComparisonOpen))
        {
            RaiseModalPresentation();
        }
    }

    partial void OnIsDarkThemeChanged(bool value) => OnPropertyChanged(nameof(ThemeIcon));

    partial void OnMaskBalancesChanged(bool value)
    {
        OnPropertyChanged(nameof(MaskIcon));
        settings.MaskBalances = value;
        foreach (var row in Deposits)
        {
            row.MaskValues = value;
        }

        RebuildActivityRows();
        if (Modal == ActiveModal.Closure)
        {
            RebuildClosureRows();
        }
    }

    partial void OnExpandedDepositIdChanged(string? value)
    {
        foreach (var row in Deposits)
        {
            row.IsExpanded = row.Deposit.Id == value;
        }
    }

    partial void OnActivityRangeIndexChanged(int value) => RebuildActivityRows();

    partial void OnActivityTypeIndexChanged(int value) => RebuildActivityRows();

    partial void OnRenameTextChanged(string? value)
    {
        RenameError = validation.RequiredName(value);
        OnPropertyChanged(nameof(RenameCounter));
        OnPropertyChanged(nameof(CanSaveRename));
    }

    public string RenameCounter => $"{RenameText?.Length ?? 0} / {DepositValidationService.MaxNameLength}";

    public bool CanSaveRename => validation.RequiredName(RenameText) is null;

    partial void OnIsClosureAcknowledgedChanged(bool value) => UpdateClosureSubmit();

    partial void OnModalChanged(ActiveModal value)
    {
        OnPropertyChanged(nameof(IsModalOpen));
        OnPropertyChanged(nameof(IsActivityOpen));
        OnPropertyChanged(nameof(IsRenameOpen));
        OnPropertyChanged(nameof(IsClosureOpen));
        RaiseModalPresentation();
    }

    public bool IsActivityOpen => Modal == ActiveModal.Activity;

    public bool IsRenameOpen => Modal == ActiveModal.Rename;

    public bool IsClosureOpen => Modal == ActiveModal.Closure;

    [RelayCommand]
    private async Task RetryAsync() => await LoadAsync();

    [RelayCommand]
    private Task OpenNewDepositAsync() => navigation.GoToAsync(Routes.OpenChoose);

    [RelayCommand]
    private void ToggleBalances() => MaskBalances = !MaskBalances;

    [RelayCommand]
    private void ToggleTheme()
    {
        var choice = themeService.IsDarkActive ? AppThemeChoice.Light : AppThemeChoice.Dark;
        settings.Theme = choice;
        themeService.Apply(choice);
    }

    private void OnActiveThemeChanged(object? sender, EventArgs e) => IsDarkTheme = themeService.IsDarkActive;

    public string MaskIcon => MaskBalances ? Icons.VisibilityOff : Icons.Visibility;

    public string ThemeIcon => IsDarkTheme ? Icons.LightMode : Icons.DarkMode;

    /// <summary>Desktop expands the band inline. Mobile opens the deposit details sheet (design).</summary>
    [RelayCommand]
    private void ToggleDeposit(string? depositId)
    {
        if (IsMobile)
        {
            DetailsRow = Deposits.FirstOrDefault(d => d.Deposit.Id == depositId);
            return;
        }

        ExpandedDepositId = ExpandedDepositId == depositId ? null : depositId;
    }

    [RelayCommand]
    private void CloseDetails() => DetailsRow = null;

    /// <summary>Actions in the details sheet close the sheet, then open the matching modal for the same deposit.</summary>
    [RelayCommand]
    private void DetailsAction(string? action)
    {
        var depositId = DetailsRow?.Deposit.Id;
        DetailsRow = null;
        switch (action)
        {
            case "activity":
                OpenActivity(depositId);
                break;
            case "rename":
                OpenRename(depositId);
                break;
            case "closure":
                OpenClosure(depositId);
                break;
        }
    }

    [RelayCommand]
    private void OpenActivity(string? depositId)
    {
        var deposit = FindDeposit(depositId);
        if (deposit is null)
        {
            return;
        }

        ModalDeposit = deposit;
        ActivityDepositTitle = deposit.Name;
        ActivityDepositSubtitle = $"{DepositTypeName(deposit.Type)} · {deposit.MaskedReference}";
        ActivityTypes.Clear();
        ActivityTypes.Add("All Activity");
        foreach (var type in session.ActivitiesFor(deposit.Id).Select(a => a.Description).Distinct())
        {
            ActivityTypes.Add(type);
        }

        ActivityRangeIndex = 0;
        ActivityTypeIndex = 0;

        // Fill the rows before the popup opens: an auto-height popup measures its content when it opens,
        // so rows added afterwards would not count towards its height.
        RebuildActivityRows();
        Modal = ActiveModal.Activity;
    }

    [RelayCommand]
    private void OpenRename(string? depositId)
    {
        var deposit = FindDeposit(depositId);
        if (deposit is null)
        {
            return;
        }

        ModalDeposit = deposit;
        RenameText = deposit.Name;
        RenameError = null;
        Modal = ActiveModal.Rename;
    }

    [RelayCommand]
    private void SaveRename()
    {
        if (ModalDeposit is null || !CanSaveRename)
        {
            return;
        }

        session.Rename(ModalDeposit, RenameText!.Trim());
        CloseModal();
    }

    [RelayCommand]
    private void OpenClosure(string? depositId)
    {
        var deposit = FindDeposit(depositId);
        if (deposit is null || deposit.IsClosed || deposit.IsClosureRequested)
        {
            return;
        }

        ModalDeposit = deposit;
        IsClosureAcknowledged = false;
        _closureLines.Clear();

        var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
        if (deposit.Type == DepositType.Savings)
        {
            ClosureTitle = "Close Savings Account";
            ClosureActionLabel = "Close Account";
            _closureSettlement = deposit.Principal + deposit.PendingInterest;
            _closureLines.Add(("Available Balance", deposit.Principal, null));
            _closureLines.Add(("Pending Interest", deposit.PendingInterest, null));
            _closureLines.Add(("Settlement Account", null, deposit.SettlementAccount));
        }
        else
        {
            ClosureTitle = "Request Early Closure";
            ClosureActionLabel = "Request Early Closure";
            var estimate = deposit.Type == DepositType.Fixed
                ? calc.FixedClosure(deposit.Principal, deposit.Rate, deposit.EarlyClosureReduction, deposit.TenureMonths,
                    calc.CompletedMonths(deposit.OpeningDate, today), IsPaidOut(deposit))
                : calc.RecurringClosure(deposit.MonthlyContribution, deposit.Rate, deposit.EarlyClosureReduction,
                    deposit.TenureMonths, deposit.InstallmentsPaid);
            _closureLines.Add((deposit.Type == DepositType.Fixed ? "Principal" : "Principal Paid", estimate.Principal, null));
            _closureLines.Add(("Accrued Interest", estimate.AccruedInterest, null));
            _closureLines.Add(("Early Closure Adjustment", estimate.Adjustment, null));
            _closureSettlement = estimate.Settlement;
        }

        RebuildClosureRows();
        Modal = ActiveModal.Closure;
        UpdateClosureSubmit();
    }

    [RelayCommand]
    private async Task SubmitClosureAsync()
    {
        if (ModalDeposit is null || !CanSubmitClosure)
        {
            return;
        }

        var deposit = ModalDeposit;
        session.RequestClosure(deposit, _closureSettlement);
        BannerText = deposit.Type == DepositType.Savings
            ? $"{deposit.Name} was closed. Simulated in this sample."
            : $"Early closure requested for {deposit.Name}. Simulated in this sample.";
        CloseModal();
        await ShowBannerAsync();
    }

    [RelayCommand]
    private void CloseModal()
    {
        Modal = ActiveModal.None;
        ModalDeposit = null;
        IsClosureAcknowledged = false;
    }

    [RelayCommand]
    private void DismissBanner()
    {
        IsBannerVisible = false;
    }

    private async Task ShowBannerAsync()
    {
        var id = ++_bannerId;
        IsBannerVisible = true;
        if (!string.IsNullOrEmpty(BannerText))
        {
            SemanticScreenReader.Announce(BannerText);
        }
        await Task.Delay(TimeSpan.FromSeconds(5));
        if (id == _bannerId && IsBannerVisible)
        {
            DismissBanner();
        }
    }

    private void UpdateClosureSubmit()
    {
        CanSubmitClosure = ModalDeposit is not null && validation.CanSubmitClosure(IsClosureAcknowledged);
    }

    /// <summary>
    /// Android back: closes the open modal first. Returns false when the page should handle back.
    /// </summary>
    public bool HandleBackPressed()
    {
        if (Modal != ActiveModal.None)
        {
            CloseModal();
            return true;
        }

        if (DetailsRow is not null)
        {
            DetailsRow = null;
            return true;
        }

        if (explore.IsComparisonOpen)
        {
            explore.CloseComparisonCommand.Execute(null);
            return true;
        }

        if (explore.IsDetailsSheetVisible)
        {
            explore.CloseDetailsCommand.Execute(null);
            return true;
        }

        return false;
    }

    private void RebuildClosureRows()
    {
        ClosureRows.Clear();
        foreach (var line in _closureLines)
        {
            ClosureRows.Add(new SummaryRow(line.Label, line.Amount is decimal amount ? Money(amount) : line.Text!));
        }

        ClosureSettlementText = Money(_closureSettlement);
    }

    private string Money(decimal amount) => MaskBalances ? "$••••••" : amount.ToString("$#,##0.00", Us);

    private static bool IsPaidOut(ExistingDeposit deposit) =>
        !string.IsNullOrEmpty(deposit.InterestPayout) && deposit.InterestPayout != "At Maturity";

    private ExistingDeposit? FindDeposit(string? id) =>
        session.Deposits.FirstOrDefault(d => d.Id == id);

    /// <summary>Exports the rows shown in the activity sheet (after the date and type filters) as a CSV statement.</summary>
    [RelayCommand]
    private Task DownloadStatementAsync()
    {
        if (!HasActivityRows)
        {
            return Task.CompletedTask;
        }

        // Statements carry the real amounts, even when the balances are masked on screen.
        var rows = _activityRecords.Select(a => new[]
        {
            a.Date.ToString("dd MMM yyyy", Us),
            a.Description,
            a.Amount.ToString("+$#,##0.00;-$#,##0.00", Us),
            "Completed"
        }).ToList();
        var title = ActivityDepositTitle ?? string.Empty;
        var account = new string(title.Select(c => char.IsLetterOrDigit(c) ? c : '_').ToArray());
        var fileName = $"Statement_{account}_{timeProvider.GetUtcNow():yyyyMMdd}.csv";
        return statements.ShareStatementAsync(fileName, $"{title} statement", rows);
    }

    private void RebuildActivityRows()
    {
        ActivityRows.Clear();
        _activityRecords.Clear();
        if (ModalDeposit is null)
        {
            HasActivityRows = false;
            return;
        }

        var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
        var start = RangeStarts[Math.Clamp(ActivityRangeIndex, 0, RangeStarts.Length - 1)];

        var typeName = ActivityTypeIndex > 0 && ActivityTypeIndex < ActivityTypes.Count
            ? ActivityTypes[ActivityTypeIndex]
            : null;

        foreach (var activity in session.ActivitiesFor(ModalDeposit.Id))
        {
            if (activity.Date < start || activity.Date > today)
            {
                continue;
            }

            if (typeName is not null && activity.Description != typeName)
            {
                continue;
            }

            _activityRecords.Add(activity);
            ActivityRows.Add(new ActivityRowViewModel(activity, MaskBalances));
        }

        HasActivityRows = ActivityRows.Count > 0;
    }

    private async Task LoadAsync()
    {
        IsLoading = true;
        HasError = false;

        // Runs from the page's async void OnAppearing, where an escaping exception ends the app. Any failure
        // becomes the error state and is logged, and IsLoading is always cleared.
        try
        {
            var result = await dataService.LoadAsync();
            if (!result.Succeeded || result.Value is null)
            {
                HasError = true;
                return;
            }

            _data = result.Value;
            session.Load(_data.Deposits, _data.Activities, _data.Accounts.FundingAccounts);
            explore.Load(_data.Products);
            RebuildRows();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Deposit Connect could not load the deposit hub.");
            HasError = true;
        }
        finally
        {
            IsLoading = false;
        }
    }

    private void OnSessionChanged(object? sender, EventArgs e) => RebuildRows();

    /// <summary>Mobile My Deposits summary line (spec R9.3): deposits that are not closed.</summary>
    public string ActiveDepositsText
    {
        get
        {
            var count = session.Deposits.Count(d => !d.IsClosed);
            return count == 1 ? "1 active deposit" : $"{count} active deposits";
        }
    }

    private void RebuildRows()
    {
        OnPropertyChanged(nameof(ActiveDepositsText));
        Deposits.Clear();
        foreach (var deposit in session.Deposits)
        {
            Deposits.Add(new DepositRowViewModel(deposit, session.ActivitiesFor(deposit.Id).Take(3).ToList())
            {
                MaskValues = MaskBalances,
                IsExpanded = deposit.Id == ExpandedDepositId,
                ExpandDuration = Motion(220),
            });
        }

        // The open details sheet shows the row object, so point it at the rebuilt row (or close it if the deposit is gone).
        if (DetailsRow is not null)
        {
            var depositId = DetailsRow.Deposit.Id;
            DetailsRow = Deposits.FirstOrDefault(d => d.Deposit.Id == depositId);
        }

        IsEmpty = Deposits.Count == 0 && _data is not null;
    }

    internal static string DepositTypeName(DepositType type) => type switch
    {
        DepositType.Savings => "Savings Account",
        DepositType.Fixed => "Fixed Deposit",
        _ => "Recurring Deposit",
    };
}

public sealed partial class DepositRowViewModel(ExistingDeposit deposit, IReadOnlyList<DepositActivity> recent) : ObservableObject
{
    private static readonly CultureInfo Us = CultureInfo.GetCultureInfo("en-US");

    public ExistingDeposit Deposit { get; } = deposit;

    [ObservableProperty]
    private bool _isExpanded;

    [ObservableProperty]
    private bool _maskValues;

    [ObservableProperty]
    private double _expandDuration = 220;

    public string Name => Deposit.Name;

    public string MaskedReference => $"{DepositHubViewModel.DepositTypeName(Deposit.Type)} {Deposit.MaskedReference}";

    public string Status => Deposit.Status;

    public bool CanClose => !Deposit.IsClosed && !Deposit.IsClosureRequested;

    public string CloseActionLabel => Deposit.Type == DepositType.Savings
        ? (Deposit.IsClosed ? "Closed" : "Close Account")
        : (Deposit.IsClosureRequested ? "Closure Requested" : "Request Early Closure");

    /// <summary>Status icon from the spec: active check_circle, locked lock, auto-debit event_repeat, payout payments, closure schedule, closed cancel.</summary>
    public string StatusIcon => Deposit.StatusKind switch
    {
        "locked" => Icons.Lock,
        "payout" => Icons.Payments,
        "autodebit" => Icons.EventRepeat,
        "closure" => Icons.Schedule,
        "closed" => Icons.Cancel,
        _ => Icons.CheckCircle,
    };

    public string DetailTitle => Deposit.Type == DepositType.Savings ? "Account Details" : "Deposit Details";

    /// <summary>Per-type detail fields from the spec (Data section). Shared by the hub band and the details page.</summary>
    public IReadOnlyList<SummaryRow> DetailRows
    {
        get
        {
            var opening = Deposit.OpeningDate.ToString("dd MMM yyyy", Us);
            var tenure = $"{Deposit.TenureMonths} months";
            if (Deposit.Type == DepositType.Savings)
            {
                return [new("Opening Date", opening), new("Interest-Credit Frequency", Deposit.InterestCreditFrequency), new("Ownership Mode", Deposit.OwnershipMode)];
            }

            if (Deposit.Type == DepositType.Fixed)
            {
                return [new("Opening Date", opening), new("Tenure", tenure), new("Interest Payout", Deposit.InterestPayout)];
            }

            return [new("Start Date", opening), new("Tenure", tenure), new("Installments", $"{Deposit.InstallmentsPaid} of {Deposit.InstallmentsTotal} Paid")];
        }
    }

    public bool HasActivities => recent.Count > 0;

    /// <summary>Latest three activity rows, masked with the same setting as the band values.</summary>
    public IReadOnlyList<ActivityRowViewModel> ActivityRows => recent.Select(a => new ActivityRowViewModel(a, MaskValues)).ToList();

    public bool IsClosedOrRequested => Deposit.IsClosed || Deposit.IsClosureRequested;

    public string ValueLabel => Deposit.ValueLabel;

    public string Value => MaskValues ? "$••••••" : Deposit.Principal.ToString("$#,##0.00", Us);

    public string Rate => Deposit.Rate.ToString("0.00%", Us) + " p.a.";

    public string DateLabel => Deposit.DateLabel;

    public string Date => Deposit.Date.ToString("dd MMM yyyy", Us);

    /// <summary>Category edge colour from the spec: Savings #2B6CB0, Fixed #087F6D, Recurring #6B5B95.</summary>
    public Color CategoryColor => Deposit.Type switch
    {
        DepositType.Savings => Color.FromArgb("#2B6CB0"),
        DepositType.Fixed => Color.FromArgb("#087F6D"),
        _ => Color.FromArgb("#6B5B95"),
    };

    public string CategoryColorKey => Deposit.Type switch
    {
        DepositType.Savings => "CategorySavings",
        DepositType.Fixed => "CategoryFixed",
        _ => "CategoryRecurring",
    };

    public string Icon => Deposit.Type switch
    {
        DepositType.Savings => Icons.Savings,
        DepositType.Fixed => Icons.LockClock,
        _ => Icons.Autorenew,
    };

    partial void OnMaskValuesChanged(bool value)
    {
        OnPropertyChanged(nameof(Value));
        OnPropertyChanged(nameof(ActivityRows));
    }
}

public sealed class ActivityRowViewModel(DepositActivity activity, bool maskValues)
{
    private static readonly CultureInfo Us = CultureInfo.GetCultureInfo("en-US");

    public string Description => activity.Description;

    public string Date => activity.Date.ToString("dd MMM yyyy", Us);

    public string Amount => maskValues ? "$••••••" : activity.Amount >= 0
        ? "+" + activity.Amount.ToString("$#,##0.00", Us)
        : "−" + Math.Abs(activity.Amount).ToString("$#,##0.00", Us);

    public string Status => "Completed";

    /// <summary>Design: "30 Nov 2026 · Completed" under each description.</summary>
    public string DateAndStatus => $"{Date} · {Status}";

    /// <summary>Credits show in the success colour; debits keep the text colour.</summary>
    public bool IsCredit => activity.Amount >= 0;
}

public sealed record SummaryRow(string Label, string Value);

public sealed class ShimmerRow { }
