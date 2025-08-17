namespace Budget.Models;

public class BudgetManager
{
    private readonly IBudgetRepo _budgetRepo;

    public BudgetManager(IBudgetRepo budgetRepo)
    {
        _budgetRepo = budgetRepo;
    }

    public decimal QueryTotalAmount(DateTime startDate, DateTime endDate)
    {
        var budgets = _budgetRepo.GetAll();

        var period = new Period(startDate, endDate);

        return budgets.Sum(budget => budget.MonthAmount(period));
    }
}