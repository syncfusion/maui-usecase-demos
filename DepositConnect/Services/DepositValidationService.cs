using System.Globalization;
using DepositConnect.Models;

namespace DepositConnect.Services;

public interface IDepositValidationService
{
    string? FundingAccount(FundingAccount? account);

    string? Amount(DepositProduct product, FundingAccount account, decimal amount);

    string? Contribution(DepositProduct product, FundingAccount account, decimal monthlyContribution);

    string? StartDate(DateOnly startDate, DateOnly today);

    string? Tenure(DepositProduct product, int tenureMonths);

    string? DepositName(string? name);

    string? RequiredName(string? name);

    string? Comparison(IReadOnlyList<DepositProduct> products);

    bool CanCreateDeposit(bool planIsValid, bool termsAccepted, bool isBusy);

    bool CanSubmitClosure(bool acknowledged);
}

public sealed class DepositValidationService : IDepositValidationService
{
    public const int MaxNameLength = 40;
    public const decimal MaxContribution = 5000m;
    public const int MaxStartDaysAhead = 90;

    private static readonly CultureInfo Us = CultureInfo.GetCultureInfo("en-US");

    public string? FundingAccount(FundingAccount? account) =>
        account is null ? "Funding account is required." : null;

    public string? Amount(DepositProduct product, FundingAccount account, decimal amount)
    {
        if (amount < product.MinAmount)
        {
            return $"Amount must be at least {product.MinAmount.ToString("$#,##0", Us)}.";
        }

        if (amount > account.Balance)
        {
            return $"Amount cannot exceed the available balance of {account.Balance.ToString("$#,##0.00", Us)}.";
        }

        return null;
    }

    public string? Contribution(DepositProduct product, FundingAccount account, decimal monthlyContribution)
    {
        if (monthlyContribution < product.MinAmount
            || monthlyContribution > MaxContribution
            || monthlyContribution != decimal.Truncate(monthlyContribution))
        {
            return $"Monthly contribution must be between {product.MinAmount.ToString("$#,##0", Us)} and {MaxContribution.ToString("$#,##0", Us)}.";
        }

        if (monthlyContribution > account.Balance)
        {
            return $"Contribution cannot exceed the available balance of {account.Balance.ToString("$#,##0.00", Us)}.";
        }

        return null;
    }

    public string? StartDate(DateOnly startDate, DateOnly today)
    {
        if (startDate < today)
        {
            return $"Start date cannot be earlier than {today:dd MMM yyyy}.";
        }

        var latest = today.AddDays(MaxStartDaysAhead);
        if (startDate > latest)
        {
            return $"Start date cannot be later than {latest:dd MMM yyyy}.";
        }

        return null;
    }

    public string? Tenure(DepositProduct product, int tenureMonths) =>
        product.TenureMonths.Contains(tenureMonths) ? null : "Select a tenure.";

    public string? DepositName(string? name) =>
        (name?.Trim().Length ?? 0) > MaxNameLength
            ? $"Deposit name cannot exceed {MaxNameLength} characters."
            : null;

    public string? RequiredName(string? name) =>
        string.IsNullOrWhiteSpace(name) ? "Deposit name is required." : DepositName(name);

    public string? Comparison(IReadOnlyList<DepositProduct> products)
    {
        if (products.Count < 2)
        {
            return "Select one more product to compare.";
        }

        if (products.Count > 3)
        {
            return "You can compare up to 3 products.";
        }

        return products.Select(p => p.Type).Distinct().Count() > 1
            ? "Compare products within one deposit type."
            : null;
    }

    public bool CanCreateDeposit(bool planIsValid, bool termsAccepted, bool isBusy) =>
        planIsValid && termsAccepted && !isBusy;

    public bool CanSubmitClosure(bool acknowledged) => acknowledged;
}
