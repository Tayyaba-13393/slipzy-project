using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SlipzyD2.Repositories.Interfaces;
using SlipzyD2.ViewModels;
using System.Security.Claims;

namespace SlipzyD2.Controllers
{
    [Authorize]
    public class WarrantiesController : Controller
    {
        private readonly IWarrantiesRepository _repository;

        public WarrantiesController(IWarrantiesRepository repository)
        {
            _repository = repository;
        }

        public async Task<IActionResult> Index(
            string filter = "all")
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Challenge();

            var records = (await _repository
                .GetWarrantyRecordsAsync(userId))
                .ToList();

            filter = filter.ToLowerInvariant();

            if (filter == "active")
            {
                records = records.Where(x =>
                    x.WarrantyActive ||
                    x.ReturnWindowActive).ToList();
            }
            else if (filter == "expired")
            {
                records = records.Where(x =>
                    (x.WarrantyExpiry.HasValue &&
                     !x.WarrantyActive) ||
                    (x.ReturnDeadline.HasValue &&
                     !x.ReturnWindowActive))
                    .ToList();
            }
            else
            {
                filter = "all";
            }

            return View(new WarrantiesViewModel
            {
                Filter = filter,
                Records = records
            });
        }
    }
}
