using DepositConnect.Models;

namespace DepositConnect.Services;

public interface IDepositSessionService
{
    IReadOnlyList<ExistingDeposit> Deposits { get; }

    event EventHandler? Changed;

    void Load(IEnumerable<ExistingDeposit> deposits);

    ExistingDeposit CreateDeposit(DepositPlan plan, string name, DateOnly today);

    void Rename(ExistingDeposit deposit, string name);

    void RequestClosure(ExistingDeposit deposit);

    int CountByType(DepositType type);
}

/// <summary>
/// In-memory deposit list for the session. Nothing is written to disk and no money moves.
/// </summary>
public sealed class DepositSessionService : IDepositSessionService
{
    private readonly List<ExistingDeposit> _deposits = [];
    private int _nextId = 6842;

    public IReadOnlyList<ExistingDeposit> Deposits => _deposits;

    public event EventHandler? Changed;

    public void Load(IEnumerable<ExistingDeposit> deposits)
    {
        _deposits.Clear();
        _deposits.AddRange(deposits);
        Changed?.Invoke(this, EventArgs.Empty);
    }

    public ExistingDeposit CreateDeposit(DepositPlan plan, string name, DateOnly today)
    {
        var isFixed = plan.Product.Type == DepositType.Fixed;
        var deposit = new ExistingDeposit
        {
            Id = $"dep-new-{_nextId}",
            Name = name,
            Type = plan.Product.Type,
            MaskedReference = NextMaskedReference(),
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
            InterestCreditFrequency = string.Empty,
            OwnershipMode = "Individual",
        };
        _deposits.Insert(0, deposit);
        Changed?.Invoke(this, EventArgs.Empty);
        return deposit;
    }

    public void Rename(ExistingDeposit deposit, string name)
    {
        deposit.Name = name;
        Changed?.Invoke(this, EventArgs.Empty);
    }

    public void RequestClosure(ExistingDeposit deposit)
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
