namespace SlipzyD2.Models
{
    public class ExpenseSummary
    {
        public int PurchaseId { get; set; }
        public string StoreName { get; set; } = "";
        public string CategoryName { get; set; } = "";
        public DateTime PurchaseDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string? ProductNames { get; set; }
    }
}
