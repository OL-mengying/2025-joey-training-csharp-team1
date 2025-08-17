namespace Budget.Models;

public interface IBudgetRepo
{
    IEnumerable<Budget> GetAll();
}