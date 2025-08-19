using Budget.Models;
using NSubstitute;

namespace Budget.Test;

public class BudgetManagerTests
{
    private BudgetManager _manager;
    private IBudgetRepo _repoSub;

    [SetUp]
    public void Setup()
    {
        _repoSub = Substitute.For<IBudgetRepo>();
        _manager = new BudgetManager(_repoSub);
    }

    [Test]
    public void QueryTotalAmount_GivenDataRange_ShouldReturnsCorrectAmount()
    {
        // Arrange
        SetUpRepoGetAllMethod();

        // Act
        var result = _manager.QueryTotalAmount(GivenStartDate(), GivenEndDate());

        // Assert
        // 6/29~6/30: 2天, 1000/30*2
        // 7月: 31天, 3100/31*31
        // 8/1~8/14: 14天, 3100/31*14
        var expected = 1000m/30*2 + 3100m/31*31 + 3100m/31*14;
        Assert.That(result, Is.EqualTo(expected));
    }

    private void SetUpRepoGetAllMethod()
    {
        var budgets = new List<Models.Budget>
        {
            new() { YearMonth = "202405", Amount = 10030 },
            new() { YearMonth = "202406", Amount = 1000 },
            new() { YearMonth = "202407", Amount = 3100 },
            new() { YearMonth = "202408", Amount = 3100 }
        };
        _repoSub.GetAll().Returns(budgets);
    }

    private static DateTime GivenEndDate()
    {
        return new DateTime(2024, 8, 14);
    }

    private static DateTime GivenStartDate()
    {
        return new DateTime(2024, 6, 29);
    }
}