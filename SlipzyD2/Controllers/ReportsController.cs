using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SlipzyD2.Repositories.Interfaces;
using SlipzyD2.ViewModels;
using System.Security.Claims;
using System.Text;

namespace SlipzyD2.Controllers
{
    [Authorize]
    public class ReportsController : Controller
    {
        private readonly IReportsRepository _repository;

        public ReportsController(IReportsRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> Index(
            DateTime? fromDate,
            DateTime? toDate)
        {
            if (fromDate.HasValue &&
                toDate.HasValue &&
                fromDate.Value.Date > toDate.Value.Date)
            {
                ModelState.AddModelError(
                    "",
                    "From date cannot be after to date.");

                return View(new ReportsViewModel
                {
                    FromDate = fromDate,
                    ToDate = toDate
                });
            }

            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Challenge();

            var data = await _repository.GetReportDataAsync(
                userId,
                fromDate,
                toDate);

            return View(new ReportsViewModel
            {
                FromDate = fromDate,
                ToDate = toDate,
                TotalPurchases = data.TotalPurchases,
                TotalSpent = data.TotalSpent,
                AveragePurchase = data.AveragePurchase,
                CategoryTotals = data.CategoryTotals,
                Purchases = data.Purchases
            });
        }

        [HttpGet]
        public async Task<IActionResult> ExportCsv(
            DateTime? fromDate,
            DateTime? toDate)
        {
            if (fromDate.HasValue &&
                toDate.HasValue &&
                fromDate.Value.Date > toDate.Value.Date)
            {
                return BadRequest(
                    "Invalid report date range.");
            }

            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Challenge();

            var data = await _repository.GetReportDataAsync(
                userId,
                fromDate,
                toDate);

            var csv = new StringBuilder();

            csv.AppendLine(
                "Purchase ID,Store,Category,Date,Products,Amount");

            static string Escape(string? value)
            {
                return "\"" +
                    (value ?? "").Replace("\"", "\"\"") +
                    "\"";
            }

            foreach (var purchase in data.Purchases)
            {
                csv.AppendLine(string.Join(",",
                    purchase.PurchaseId,
                    Escape(purchase.StoreName),
                    Escape(purchase.CategoryName),
                    purchase.PurchaseDate.ToString("yyyy-MM-dd"),
                    Escape(purchase.ProductNames),
                    purchase.TotalAmount.ToString(
                        "0.00",
                        System.Globalization.CultureInfo.InvariantCulture)
                ));
            }

            var bytes = Encoding.UTF8.GetPreamble()
                .Concat(Encoding.UTF8.GetBytes(csv.ToString()))
                .ToArray();

            return File(
                bytes,
                "text/csv",
                "Slipzy-Report.csv");
        }
    }
}
