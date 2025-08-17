namespace Budget.Models;

public class Budget
{
    public string YearMonth { get; set; }
    public decimal Amount { get; set; }

    private DateTime FirstDay()
    {
        return DateTime.ParseExact(YearMonth, "yyyyMM", null);
    }

    private DateTime LastDay()
    {
        return FirstDay().AddMonths(1).AddDays(-1);
    }

    private int DaysInMonth()
    {
        return DateTime.DaysInMonth(FirstDay().Year, FirstDay().Month);
    }

    private decimal DailyAmount()
    {
        return Amount / DaysInMonth();
    }

    private Period CreatePeriod()
    {
        return new Period(FirstDay(), LastDay());
    }

    public decimal MonthAmount(Period period)
    {
        return DailyAmount() * period.OverlapDays(CreatePeriod());
    }
}