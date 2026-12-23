

using SlipzyD2.Models;

namespace SlipzyD2.ViewModels
{
    public class WarrantiesViewModel
    {
        public string Filter { get; set; } = "all";

        public List<WarrantyRecord> Records { get; set; } = new();

        public int ActiveWarranties =>
            Records.Count(x => x.WarrantyActive);

        public int ExpiredWarranties =>
            Records.Count(x =>
                x.WarrantyExpiry.HasValue &&
                !x.WarrantyActive);

        public int ActiveReturns =>
            Records.Count(x => x.ReturnWindowActive);

        public int ExpiringSoon =>
            Records.Count(x =>
                x.WarrantyActive &&
                x.DaysUntilExpiry.HasValue &&
                x.DaysUntilExpiry.Value >= 0 &&
                x.DaysUntilExpiry.Value <= 30);
    }
}
