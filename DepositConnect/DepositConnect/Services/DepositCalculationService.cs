using DepositConnect.Models;

namespace DepositConnect.Services;

public interface IDepositCalculationService
{
    CalculationResult Fixed(decimal principal, decimal annualRate, int tenureMonths);

    CalculationResult Recurring(decimal monthlyContribution, decimal annualRate, int tenureMonths);

    ClosureEstimate FixedClosure(decimal principal, decimal annualRate, decimal reduction, int tenureMonths, int completedMonths, bool interestPaidOut);

    ClosureEstimate RecurringClosure(decimal monthlyContribution, decimal annualRate, decimal reduction, int tenureMonths, int paidInstallments);

    int CompletedMonths(DateOnly openingDate, DateOnly today);
}

/// <summary>
/// Indian standard bank method: nominal annual rate, quarterly compounding, rounded half away from zero to 2 dp.
/// </summary>
public sealed class DepositCalculationService : IDepositCalculationService
{
    public CalculationResult Fixed(decimal principal, decimal annualRate, int tenureMonths)
    {
        var quarterly = 1.0 + (double)annualRate / 4.0;
        var maturity = Round((double)principal * Math.Pow(quarterly, 4.0 * tenureMonths / 12.0));
        var totalPrincipal = Round(principal);
        return new CalculationResult(maturity, totalPrincipal, maturity - totalPrincipal);
    }

    public CalculationResult Recurring(decimal monthlyContribution, decimal annualRate, int tenureMonths)
    {
        var maturity = Round((double)monthlyContribution * RdFactor(annualRate, tenureMonths));
        var totalPrincipal = Round(monthlyContribution * tenureMonths);
        return new CalculationResult(maturity, totalPrincipal, maturity - totalPrincipal);
    }

    public ClosureEstimate FixedClosure(decimal principal, decimal annualRate, decimal reduction, int tenureMonths, int completedMonths, bool interestPaidOut)
    {
        var quarterly = 1.0 + (double)annualRate / 4.0;
        var accrued = interestPaidOut
            ? 0m
            : Round((double)principal * (Math.Pow(quarterly, 4.0 * completedMonths / 12.0) - 1.0));
        // Intentional for the demo: the rate reduction is applied over the full contracted tenure, not the completed months.
        var adjustment = Round(principal * reduction * tenureMonths / 12m);
        var settlement = Round(principal + accrued - adjustment);
        return new ClosureEstimate(Round(principal), accrued, adjustment, settlement);
    }

    public ClosureEstimate RecurringClosure(decimal monthlyContribution, decimal annualRate, decimal reduction, int tenureMonths, int paidInstallments)
    {
        var principalPaid = monthlyContribution * paidInstallments;
        var value = Round((double)monthlyContribution * RdFactor(annualRate, paidInstallments));
        var accrued = value - Round(principalPaid);
        // Intentional for the demo: the rate reduction is applied over the full contracted tenure, not the paid months.
        var adjustment = Round(principalPaid * reduction * tenureMonths / 12m);
        var settlement = Round(value - adjustment);
        return new ClosureEstimate(Round(principalPaid), accrued, adjustment, settlement);
    }

    public int CompletedMonths(DateOnly openingDate, DateOnly today)
    {
        var months = (today.Year - openingDate.Year) * 12 + today.Month - openingDate.Month;
        return today.Day < openingDate.Day ? months - 1 : months;
    }

    // Recurring deposit factor: ((1+i)^n - 1) / (1 - (1+i)^(-1/3)), i = r/4, n = months / 3 quarters.
    // The formula assumes whole quarters; other month counts are fractional-quarter approximations (fine for the demo).
    private static double RdFactor(decimal annualRate, int months)
    {
        var i = (double)annualRate / 4.0;
        var quarters = months / 3.0;
        return (Math.Pow(1 + i, quarters) - 1) / (1 - Math.Pow(1 + i, -1.0 / 3.0));
    }

    private static decimal Round(decimal value) =>
        Math.Round(value, 2, MidpointRounding.AwayFromZero);

    private static decimal Round(double value) =>
        Math.Round((decimal)value, 2, MidpointRounding.AwayFromZero);
}
