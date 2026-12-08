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

    public bool HasRow => Row is not null;

    public bool HasActivities => Row?.HasActivities ?? false;

    public bool CanClose => Row?.CanClose ?? false;

    public string CloseActionLabel => Row?.CloseActionLabel ?? string.Empty;

    public void Load(string? depositId)
    {
        var deposit = session.Deposits.FirstOrDefault(d => d.Id == depositId);
        if (deposit is null)
        {
            Row = null;
            OnPropertyChanged(nameof(HasRow));
            OnPropertyChanged(nameof(CanClose));
            return;
        }

        var activity = session.ActivitiesFor(deposit.Id);
        Row = new DepositRowViewModel(deposit, activity.Take(3).ToList()) { MaskValues = settings.MaskBalances };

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
