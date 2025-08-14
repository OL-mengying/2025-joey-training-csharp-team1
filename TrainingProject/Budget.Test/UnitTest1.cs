namespace Budget.Test;
using NSubstitute;
using NUnit.Framework;
/// <summary>
/// 1. BudgetManager 類別  
/// * 包含方法 QueryTotalAmount(DateTime startDate, DateTime endDate)
/// * 輸入：startDate、endDate
/// * 輸出：decimal totalAmount
/// * 會透過 BudgetRepo 介面取得所有 Budget 資料
/// * 每個 Budget 包含 {string YearMonth, decimal Amount}
/// * 計算方式：將 startDate 到 endDate 之間的每一天，依據所屬月份分配金額，並加總
/// 2. BudgetRepo 介面  
/// * 方法：List<Budget> GetAll()
/// * 回傳所有 Budget 資料
/// 3. Budget 類別  
/// * 屬性：YearMonth (格式：yyyyMM)、Amount (該月總金額)
/// 4. NUnit + NSubstitute 測試  
/// * 模擬 BudgetRepo 回傳 2025/7 (310) 和 2025/8 (3100)
/// * 測試 QueryTotalAmount(2025/7/30, 2025/8/14)
/// * 驗證結果
/// </summary>
[TestFixture]
public class BudgetManagerTests
{
    [Test]
    public void QueryTotalAmount_CorrectlyCalculatesAmount()
    {
        var repo = Substitute.For<IBudgetRepo>();
        repo.GetAll().Returns(new List<Budget>
        {
            new Budget { YearMonth = "202507", Amount = 310 },
            new Budget { YearMonth = "202508", Amount = 3100 }
        });

        var manager = new BudgetManager(repo);
        var startDate = new DateTime(2025, 7, 30);
        var endDate = new DateTime(2025, 8, 14);

        // 2025/7/30~31 共2天，7月有31天，每天10元
        // 2025/8/1~14 共14天，8月有31天，每天100元
        var expected = 2 * 10 + 14 * 100; // 20 + 1400 = 1420

        var result = manager.QueryTotalAmount(startDate, endDate);

        Assert.AreEqual(expected, result);
    }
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
        var budgets = _repo.GetAll();
        decimal total = 0;

        for (var date = startDate.Date; date <= endDate.Date; date = date.AddDays(1))
        {
            var ym = date.ToString("yyyyMM");
            var budget = budgets.FirstOrDefault(b => b.YearMonth == ym);
            if (budget != null && DateTime.TryParseExact(ym + "01", "yyyyMMdd", null, System.Globalization.DateTimeStyles.None, out var firstDay))
            {
                var daysInMonth = DateTime.DaysInMonth(date.Year, date.Month);
                var dailyAmount = budget.Amount / daysInMonth;
                total += dailyAmount;
            }
        }
        return total;
    }
}
public interface IBudgetRepo
{
    List<Budget> GetAll();
}
public class Budget
{
    public string YearMonth { get; set; }
    public decimal Amount { get; set; }
}