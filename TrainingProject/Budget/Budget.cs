using System;
using System.Collections.Generic;

namespace Budget
{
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
        private Period CreatePeriod()
        {
            return new Period(FirstDay(), LastDay());
        }
        private int GetDaysInMonth()
        {
            var period = CreatePeriod();
            return (period.End - period.Start).Days + 1;
        }
        private decimal GetDailyAmount()
        {
            return Amount / GetDaysInMonth();
        }
        public decimal GetOverlappingAmount(Period period)
        {
            return GetDailyAmount() * period.GetOverlapDays(CreatePeriod());
        }
    }

    public interface IBudgetRepo
    {
        List<Budget> GetAll();
    }

    public class Period
    {
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public Period(DateTime start, DateTime end)
        {
            Start = start;
            End = end;
        }
        public int GetOverlapDays(Period other)
        {
            var overlapStart = Start > other.Start ? Start : other.Start;
            var overlapEnd = End < other.End ? End : other.End;
            if (overlapStart > overlapEnd) return 0;
            return (overlapEnd - overlapStart).Days + 1;
        }
    }
}
