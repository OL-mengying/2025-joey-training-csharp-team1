using System;
using System.Collections.Generic;
using Budget;
using NSubstitute;
using NUnit.Framework;

namespace Budget.Test
{
    /// <summary>
    /// 一、功能說明 BudgetManager 類別負責計算某一段日期(startDate~endDate)的總經費。
    /// * 依據 BudgetRepo 介面取得所有 Budget 資料。
    /// * 每個 Budget 包含 YearMonth (yyyyMM) 與 Amount (該月總經費)。
    /// * totalAmount 計算方式：將 startDate~endDate 期間，每一天所屬月份的 Amount 按比例加總。
    /// 二、主要類別與介面
    /// 1. Budget 類別
    /// * 屬性：YearMonth (string)、Amount (decimal)
    /// 2. IBudgetRepo 介面
    /// * 方法：List<budget> GetAll() </budget>
    /// 3. BudgetManager 類別
    /// * 建構式：接收 IBudgetRepo
    /// * 方法：decimal QueryTotalAmount(DateTime startDate, DateTime endDate)
    /// 三、計算邏輯
    /// * 取得所有 Budget
    /// * 依據 startDate~endDate，計算每一天所屬月份的 dailyAmount (Amount/該月天數)
    /// * 將所有天數的 dailyAmount 加總
    /// 四、測試說明
    /// * 使用 NUnit + NSubstitute
    /// * 建立 BudgetManager 測試
    /// * 模擬 BudgetRepo 回傳 2025/7 (310) 與 2025/8 (3100)
    /// * 測試 QueryTotalAmount(2025/7/30, 2025/8/14)
    /// * 驗證結果：2025/7/30~2025/7/31 共2天，2025/8/1~2025/8/14 共14天
    /// * * 2025/7 dailyAmount = 310/31
    /// * * 2025/8 dailyAmount = 3100/31
    /// * * totalAmount = 2*(310/31) + 14*(3100/31)
    /// 五、實作步驟
    /// 1. 在 Budget 專案新增 Budget.cs、IBudgetRepo.cs、BudgetManager.cs
    /// 2. 在 Budget.Test 專案新增 BudgetManagerTests.cs，引用 NSubstitute、NUnit
    /// </summary>
    public class BudgetManagerTests
    {
        [Test]
        public void QueryTotalAmount_CalculateCorrectly()
        {
            // Arrange
            var repo = Substitute.For<IBudgetRepo>();
            repo.GetAll().Returns(new List<Budget>
            {
                new Budget { YearMonth = "202507", Amount = 310 },
                new Budget { YearMonth = "202508", Amount = 3100 }
            });
            var manager = new BudgetManager(repo);
            var startDate = new DateTime(2025, 7, 30);
            var endDate = new DateTime(2025, 8, 14);

            // Act
            var result = manager.QueryTotalAmount(startDate, endDate);

            // Assert
            // 2025/7/30~31: 2天, 2025/8/1~14: 14天
            // 2025/7 daily = 310/31, 2025/8 daily = 3100/31
            var expected = 2 * (310m / 31) + 14 * (3100m / 31);
            Assert.AreEqual(expected, result);
        }
    }
}

