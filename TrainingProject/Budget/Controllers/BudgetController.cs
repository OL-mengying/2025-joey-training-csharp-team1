using System;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace Budget.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class BudgetController : ControllerBase
    {
        private readonly IBudgetRepo _budgetRepo;

        public BudgetController(IBudgetRepo budgetRepo)
        {
            _budgetRepo = budgetRepo;
        }

        [HttpGet("QueryTotalAmount")]
        public decimal QueryTotalAmount([FromQuery] DateTime start, [FromQuery] DateTime end)
        {
            var period = new Period(start, end);
            var budgets = _budgetRepo.GetAll();
            return budgets.Sum(budget => budget.GetOverlappingAmount(period));
        }
    }
}
