namespace DepositConnect.Models;

public enum DepositType
{
    Savings,
    Fixed,
    Recurring
}

public sealed class DepositProduct
{
    public string Id { get; set; } = "";
    public DepositType Type { get; set; }
    public string Name { get; set; } = "";
    public string Purpose { get; set; } = "";
    public decimal Rate { get; set; }
    public decimal RateMin { get; set; }
    public decimal RateMax { get; set; }
    public List<int> TenureMonths { get; set; } = [];
    public decimal MinAmount { get; set; }
    public string ContributionMethod { get; set; } = "";
    public string ContributionFrequency { get; set; } = "";
    public string ContributionFlexibility { get; set; } = "";
    public string Liquidity { get; set; } = "";
    public string InterestPayout { get; set; } = "";
    public decimal EarlyClosureReduction { get; set; }
    public string AutomaticRenewal { get; set; } = "";
    public string AutoDebit { get; set; } = "";

    public bool HasTenureRange => TenureMonths.Count > 1;
    public int DefaultTenureMonths => TenureMonths[0];
}

public sealed class ExistingDeposit
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public DepositType Type { get; set; }
    public string MaskedReference { get; set; } = "";
    public string Status { get; set; } = "";
    public string StatusKind { get; set; } = "";
    public decimal Principal { get; set; }
    public string ValueLabel { get; set; } = "";
    public decimal Rate { get; set; }
    public string DateLabel { get; set; } = "";
    public DateOnly Date { get; set; }
    public DateOnly OpeningDate { get; set; }
    public int TenureMonths { get; set; }
    public string InterestPayout { get; set; } = "";
    public decimal EarlyClosureReduction { get; set; }
    public string SettlementAccount { get; set; } = "";
    public decimal PendingInterest { get; set; }
    public decimal MonthlyContribution { get; set; }
    public int InstallmentsPaid { get; set; }
    public int InstallmentsTotal { get; set; }
    public string InterestCreditFrequency { get; set; } = "";
    public string OwnershipMode { get; set; } = "";
    public List<string> ActivityIds { get; set; } = [];

    public bool IsClosureRequested { get; set; }
    public bool IsClosed { get; set; }
    public decimal? SettlementAmount { get; set; }
}

public sealed class DepositActivity
{
    public string Id { get; set; } = "";
    public string DepositId { get; set; } = "";
    public string Description { get; set; } = "";
    public DateOnly Date { get; set; }
    public decimal Amount { get; set; }
    public string Kind { get; set; } = "";
}

public sealed class FundingAccount
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string MaskedReference { get; set; } = "";
    public decimal Balance { get; set; }

    public string DisplayName => $"{Name} {MaskedReference}";
}

public sealed class CustomerProfile
{
    public string Name { get; set; } = "";
    public string Initials { get; set; } = "";
    public string Reference { get; set; } = "";
    public string Currency { get; set; } = "";
    public string Region { get; set; } = "";
}

public sealed class AccountsData
{
    public CustomerProfile Customer { get; set; } = new();
    public List<FundingAccount> FundingAccounts { get; set; } = [];
    public Dictionary<string, string> SettlementAccounts { get; set; } = [];
    public decimal PendingInterest { get; set; }
}

public sealed record CalculationResult(decimal Maturity, decimal TotalPrincipal, decimal Interest);

public sealed record ClosureEstimate(
    decimal Principal,
    decimal AccruedInterest,
    decimal Adjustment,
    decimal Settlement);

public sealed record DepositPlan(
    DepositProduct Product,
    FundingAccount Account,
    decimal Amount,
    int TenureMonths,
    DateOnly StartDate,
    string Name);
