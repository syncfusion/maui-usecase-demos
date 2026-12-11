using DepositConnect.Models;

namespace DepositConnect.Services;

public interface IDepositSessionService
{
    IReadOnlyList<ExistingDeposit> Deposits { get; }

    IReadOnlyList<FundingAccount> FundingAccounts { get; }

    event EventHandler? Changed;

    void Load(IEnumerable<ExistingDeposit> deposits, IEnumerable<DepositActivity> activities, IEnumerable<FundingAccount> accounts);

    IReadOnlyList<DepositActivity> ActivitiesFor(string depositId);

    ExistingDeposit CreateDeposit(DepositPlan plan);

    void Rename(ExistingDeposit deposit, string name);

    void RequestClosure(ExistingDeposit deposit, decimal settlement);

    int CountByType(DepositType type);
}

/// <summary>
/// In-memory deposit list for the session. Nothing is written to disk and no money moves.
/// </summary>
public sealed class DepositSessionService : IDepositSessionService
{
    private readonly List<ExistingDeposit> _deposits = [];
    private readonly List<DepositActivity> _activities = [];
    private readonly List<FundingAccount> _accounts = [];
    private int _nextId = 6842;

    public IReadOnlyList<ExistingDeposit> Deposits => _deposits;

    public IReadOnlyList<FundingAccount> FundingAccounts => _accounts;

    public event EventHandler? Changed;

    public void Load(IEnumerable<ExistingDeposit> deposits, IEnumerable<DepositActivity> activities, IEnumerable<FundingAccount> accounts)
    {
        _deposits.Clear();
        _deposits.AddRange(deposits);
        _activities.Clear();
        _activities.AddRange(activities);
        _accounts.Clear();
        _accounts.AddRange(accounts);
        Changed?.Invoke(this, EventArgs.Empty);
    }

    public IReadOnlyList<DepositActivity> ActivitiesFor(string depositId) =>
        _activities.Where(a => a.DepositId == depositId).OrderByDescending(a => a.Date).ToList();

    public ExistingDeposit CreateDeposit(DepositPlan plan)
    {
        var isFixed = plan.Product.Type == DepositType.Fixed;
        var id = $"dep-new-{_nextId}";
        var reference = NextMaskedReference();

        var deposit = new ExistingDeposit
        {
            Id = id,
            Name = plan.Name,
            Type = plan.Product.Type,
            MaskedReference = reference,
            Status = isFixed ? "Active" : "Auto-Debit Active",
            StatusKind = isFixed ? "active" : "autodebit",
            Principal = plan.Amount,
            ValueLabel = isFixed ? "Principal" : "Principal Paid",
            Rate = plan.Product.Rate,
            DateLabel = isFixed ? "Maturity Date" : "Next Contribution",
            Date = isFixed ? plan.StartDate.AddMonths(plan.TenureMonths) : plan.StartDate.AddMonths(1),
            OpeningDate = plan.StartDate,
            TenureMonths = plan.TenureMonths,
            InterestPayout = isFixed ? "At Maturity" : string.Empty,
            EarlyClosureReduction = plan.Product.EarlyClosureReduction,
            SettlementAccount = "Linked Settlement Account •••• 3807",
            MonthlyContribution = isFixed ? 0 : plan.Amount,
            InstallmentsPaid = isFixed ? 0 : 1,
            InstallmentsTotal = isFixed ? 0 : plan.TenureMonths,
            OwnershipMode = "Individual",
        };

        _deposits.Insert(0, deposit);
        _activities.Add(new DepositActivity
        {
            Id = $"act-{id}",
            DepositId = id,
            Description = isFixed ? "Deposit Opened" : "Monthly Contribution",
            Date = plan.StartDate,
            Amount = plan.Amount,
            Kind = "credit",
        });
        plan.Account.Balance -= plan.Amount;
        Changed?.Invoke(this, EventArgs.Empty);
        return deposit;
    }

    public void Rename(ExistingDeposit deposit, string name)
    {
        deposit.Name = name;
        Changed?.Invoke(this, EventArgs.Empty);
    }

    public void RequestClosure(ExistingDeposit deposit, decimal settlement)
    {
        if (deposit.Type == DepositType.Savings)
        {
            deposit.IsClosed = true;
            deposit.Status = "Closed";
            deposit.StatusKind = "closed";
        }
        else
        {
            deposit.IsClosureRequested = true;
            deposit.Status = "Closure Requested";
            deposit.StatusKind = "closure";
        }

        deposit.SettlementAmount = settlement;
        Changed?.Invoke(this, EventArgs.Empty);
    }

    public int CountByType(DepositType type) =>
        _deposits.Count(d => d.Type == type && !d.IsClosed);

    private string NextMaskedReference()
    {
        var used = _deposits.Select(d => d.MaskedReference).ToHashSet();
        string reference;
        do
        {
            reference = $"•••• {_nextId++}";
        }
        while (used.Contains(reference));
        return reference;
    }
}
