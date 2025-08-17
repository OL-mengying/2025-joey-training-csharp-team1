namespace Budget.Models;

public class Period
{
    public Period(DateTime startDate, DateTime endDate)
    {
        StartDate = startDate;
        EndDate = endDate;
    }

    private DateTime StartDate { get; set; }
    private DateTime EndDate { get; set; }

    public int OverlapDays(Period anotherPeriod)
    {
        if (StartDate > anotherPeriod.EndDate || EndDate < anotherPeriod.StartDate)
        {
            return 0;
        }

        var overlapStart = StartDate > anotherPeriod.StartDate ? StartDate : anotherPeriod.StartDate;
        var overlapEnd = EndDate < anotherPeriod.EndDate ? EndDate : anotherPeriod.EndDate;

        return (overlapEnd - overlapStart).Days + 1;
    }
}