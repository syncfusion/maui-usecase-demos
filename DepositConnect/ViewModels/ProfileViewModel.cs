using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DepositConnect.Models;
using DepositConnect.Services;

namespace DepositConnect.ViewModels;

public sealed partial class ProfileViewModel(
    IDepositDataService dataService,
    IDepositSessionService session,
    INavigationService navigation) : ObservableObject
{
    public string Name { get; private set; } = "";

    public string Initials { get; private set; } = "";

    public string Reference { get; private set; } = "";

    public string Currency { get; private set; } = "";

    public string Region { get; private set; } = "";

    public int SavingsCount => session.CountByType(DepositType.Savings);

    public int FixedCount => session.CountByType(DepositType.Fixed);

    public int RecurringCount => session.CountByType(DepositType.Recurring);

    public async Task LoadAsync()
    {
        var result = await dataService.LoadAsync();
        if (result.Value is null)
        {
            return;
        }

        var customer = result.Value.Accounts.Customer;
        Name = customer.Name;
        Initials = customer.Initials;
        Reference = customer.Reference;
        Currency = customer.Currency;
        Region = customer.Region;
        OnPropertyChanged(string.Empty);
    }

    [RelayCommand]
    private Task BackAsync() => navigation.BackAsync();
}
