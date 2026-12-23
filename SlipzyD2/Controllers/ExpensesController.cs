
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SlipzyD2.Repositories.Interfaces;
using SlipzyD2.ViewModels;
using System.Security.Claims;

namespace SlipzyD2.Controllers
{
    [Authorize]
    public class ExpensesController : Controller
    {
        private readonly IExpensesRepository _repository;

        public ExpensesController(IExpensesRepository repository)
        {
            _repository = repository;
        }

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

                return View(new ExpensesViewModel
                {
                    FromDate = fromDate,
                    ToDate = toDate
                });
            }

            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Challenge();

            var expenses = await _repository.GetExpensesAsync(
                userId,
                fromDate,
                toDate);

            return View(new ExpensesViewModel
            {
                FromDate = fromDate,
                ToDate = toDate,
                Expenses = expenses.ToList()
            });
        }
    }
}
