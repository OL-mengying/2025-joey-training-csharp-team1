using System;
using System.Collections.Generic;
using System.Linq;

namespace Budget
{
    public class Budget
    {
        public string YearMonth { get; set; }
        public decimal Amount { get; set; }
    }

    public interface IBudgetRepo
    {
        List<Budget> GetAll();
    }

    public class BudgetManager
    {
        private readonly IBudgetRepo _repo;
        public BudgetManager(IBudgetRepo repo)
        {
            _repo = repo;
        }

        public decimal QueryTotalAmount(DateTime startDate, DateTime endDate)
        {
            if (endDate < startDate) return 0;
            var budgets = _repo.GetAll();
            decimal total = 0;
            for (var date = startDate.Date; date <= endDate.Date; date = date.AddDays(1))
            {
                var ym = date.ToString("yyyyMM");
                var budget = budgets.FirstOrDefault(b => b.YearMonth == ym);
                if (budget != null)
                {
                    var daysInMonth = DateTime.DaysInMonth(date.Year, date.Month);
                    var dailyAmount = budget.Amount / daysInMonth;
                    total += dailyAmount;
                }
            }
            return total;
        }
    }
}

