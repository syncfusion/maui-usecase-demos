using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DepositConnect.Models;
using DepositConnect.Services;

namespace DepositConnect.ViewModels;

/// <summary>
/// Mobile deposit details page: one deposit with its details, recent activity and actions.
/// Rename and closure are performed by the hub, so the actions navigate back with a modal request.
/// </summary>
public sealed partial class DepositDetailsViewModel(
    IDepositSessionService session,
    ISettingsService settings,
    INavigationService navigation) : ObservableObject
{
    [ObservableProperty]
    private DepositRowViewModel? _row;

    public ObservableCollection<SummaryRow> AccountDetails { get; } = [];

    public ObservableCollection<ActivityRowViewModel> Activities { get; } = [];

    public bool HasRow => Row is not null;

    public bool HasActivities => Activities.Count > 0;

    public bool CanClose => Row?.CanClose ?? false;

    public string CloseActionLabel => Row?.CloseActionLabel ?? string.Empty;

    public void Load(string? depositId)
    {
        var deposit = session.Deposits.FirstOrDefault(d => d.Id == depositId);
        AccountDetails.Clear();
        Activities.Clear();
        if (deposit is null)
        {
            Row = null;
            OnPropertyChanged(nameof(HasRow));
            OnPropertyChanged(nameof(CanClose));
            return;
        }

        var activity = session.ActivitiesFor(deposit.Id);
        var mask = settings.MaskBalances;
        Row = new DepositRowViewModel(deposit, activity.Take(3).ToList()) { MaskValues = mask };
        foreach (var item in activity.Take(3))
        {
            Activities.Add(new ActivityRowViewModel(item, mask));
        }

        AccountDetails.Add(new SummaryRow("Opening Date", deposit.OpeningDate.ToString("dd MMM yyyy", System.Globalization.CultureInfo.GetCultureInfo("en-US"))));
        if (deposit.TenureMonths > 0)
        {
            AccountDetails.Add(new SummaryRow("Tenure", $"{deposit.TenureMonths} months"));
        }

        if (!string.IsNullOrEmpty(deposit.InterestPayout))
        {
            AccountDetails.Add(new SummaryRow("Interest Payout", deposit.InterestPayout));
        }

        if (!string.IsNullOrEmpty(deposit.SettlementAccount))
        {
            AccountDetails.Add(new SummaryRow("Settlement Account", deposit.SettlementAccount));
        }

        OnPropertyChanged(nameof(HasRow));
        OnPropertyChanged(nameof(HasActivities));
        OnPropertyChanged(nameof(CanClose));
        OnPropertyChanged(nameof(CloseActionLabel));
    }

    [RelayCommand]
    private Task BackAsync() => navigation.BackAsync();

    [RelayCommand]
    private Task RenameAsync() => RequestModalAsync("rename");

    [RelayCommand]
    private Task CloseAccountAsync() => RequestModalAsync("closure");

    private Task RequestModalAsync(string action)
    {
        if (Row is null)
        {
            return Task.CompletedTask;
        }

        return navigation.GoToAsync($"//{Routes.Hub}?modal={action}&id={Uri.EscapeDataString(Row.Deposit.Id)}");
    }
}
