

using Microsoft.AspNetCore.Mvc;
using SlipzyD2.Models;
using SlipzyD2.Repositories.Interfaces;
using System.Security.Claims;

namespace SlipzyD2.ViewComponents
{
    public class RecentlyViewedPurchaseViewComponent : ViewComponent
    {
        private readonly IPurchaseRepository _repository;

        public RecentlyViewedPurchaseViewComponent(
            IPurchaseRepository repository)
        {
            _repository = repository;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            int? purchaseId =
                HttpContext.Session.GetInt32("LastViewedPurchaseId");

            if (!purchaseId.HasValue)
            {
                return View("Default", (Purchase?)null);
            }

            string? userId = UserClaimsPrincipal
                .FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return View("Default", (Purchase?)null);
            }

            Purchase? purchase = await _repository.GetByIdAsync(
                purchaseId.Value,
                userId
            );

            return View("Default", purchase);
        }
    }
}
