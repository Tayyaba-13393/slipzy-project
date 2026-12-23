
namespace SlipzyD2.Models
{
    public class ReportsData
    {
        public int TotalPurchases { get; set; }

        public decimal TotalSpent { get; set; }

        public decimal AveragePurchase { get; set; }

        public List<ReportCategoryTotal> CategoryTotals { get; set; }
            = new();

        public List<ExpenseSummary> Purchases { get; set; }
            = new();
    }
}
