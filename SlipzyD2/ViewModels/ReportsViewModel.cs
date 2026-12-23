using SlipzyD2.Models;

namespace SlipzyD2.ViewModels
{
    public class ReportsViewModel
    {
        public DateTime? FromDate { get; set; }

        public DateTime? ToDate { get; set; }

        public int TotalPurchases { get; set; }

        public decimal TotalSpent { get; set; }

        public decimal AveragePurchase { get; set; }

        public List<ReportCategoryTotal> CategoryTotals
        { get; set; } = new();

        public List<ExpenseSummary> Purchases
        { get; set; } = new();
    }
}
