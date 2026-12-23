namespace SlipzyD2.Models
{
    public class WarrantyRecord
    {
        public int PurchaseId { get; set; }

        public string StoreName { get; set; } = "";

        public string? ProductNames { get; set; }

        public DateTime PurchaseDate { get; set; }

        public DateTime? WarrantyStart { get; set; }

        public int? WarrantyMonths { get; set; }

        public DateTime? WarrantyExpiry { get; set; }

        public DateTime? ReturnDeadline { get; set; }

        public bool WarrantyActive =>
            WarrantyExpiry.HasValue &&
            WarrantyExpiry.Value.Date >= DateTime.Today;

        public bool ReturnWindowActive =>
            ReturnDeadline.HasValue &&
            ReturnDeadline.Value.Date >= DateTime.Today;

        public int? DaysUntilExpiry =>
            WarrantyExpiry.HasValue
                ? (WarrantyExpiry.Value.Date - DateTime.Today).Days
                : null;

        public int WarrantyProgress
        {
            get
            {
                if (!WarrantyStart.HasValue ||
                    !WarrantyExpiry.HasValue ||
                    !WarrantyMonths.HasValue ||
                    WarrantyMonths.Value <= 0)
                    return 0;

                var totalDays =
                    (WarrantyExpiry.Value.Date -
                     WarrantyStart.Value.Date).TotalDays;

                if (totalDays <= 0)
                    return 0;

                var remainingDays =
                    (WarrantyExpiry.Value.Date -
                     DateTime.Today).TotalDays;

                var elapsed =
                    totalDays - remainingDays;

                return Math.Clamp(
                    (int)(elapsed / totalDays * 100),
                    0, 100);
            }
        }
    }
}
