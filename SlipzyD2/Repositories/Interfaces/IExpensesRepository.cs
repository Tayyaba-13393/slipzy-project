using SlipzyD2.Models;

namespace SlipzyD2.Repositories.Interfaces
{
    public interface IExpensesRepository
    {
        Task<IEnumerable<ExpenseSummary>> GetExpensesAsync(
            string userId,
            DateTime? fromDate,
            DateTime? toDate);
    }
}
