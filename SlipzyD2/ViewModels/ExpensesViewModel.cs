
using SlipzyD2.Models;

namespace SlipzyD2.ViewModels
{
    public class ExpensesViewModel
    {
        public DateTime? FromDate { get; set; }

        public DateTime? ToDate { get; set; }

        public List<ExpenseSummary> Expenses { get; set; } = new();

        public decimal TotalSpent =>
            Expenses.Sum(x => x.TotalAmount);

        public int TotalPurchases => Expenses.Count;

        public decimal AverageSpending =>
            TotalPurchases > 0
                ? TotalSpent / TotalPurchases
                : 0;

        public List<MonthlyExpense> MonthlyExpenses =>
            Expenses
                .GroupBy(x => new
                {
                    x.PurchaseDate.Year,
                    x.PurchaseDate.Month
                })
                .OrderBy(x => x.Key.Year)
                .ThenBy(x => x.Key.Month)
                .Select(x => new MonthlyExpense
                {
                    Month = new DateTime(
                        x.Key.Year, x.Key.Month, 1)
                        .ToString("MMM yyyy"),

                    Amount = x.Sum(y => y.TotalAmount)
                })
                .ToList();

        public List<CategoryExpense> CategoryExpenses =>
            Expenses
                .GroupBy(x => x.CategoryName)
                .Select(x => new CategoryExpense
                {
                    Category = x.Key,
                    Amount = x.Sum(y => y.TotalAmount)
                })
                .OrderByDescending(x => x.Amount)
                .ToList();
    }

    public class MonthlyExpense
    {
        public string Month { get; set; } = "";

        public decimal Amount { get; set; }
    }

    public class CategoryExpense
    {
        public string Category { get; set; } = "";

        public decimal Amount { get; set; }
    }
}
