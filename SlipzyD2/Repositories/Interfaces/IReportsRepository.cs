
using SlipzyD2.Models;

namespace SlipzyD2.Repositories.Interfaces
{
    public interface IReportsRepository
    {
        Task<ReportsData> GetReportDataAsync(
            string userId,
            DateTime? fromDate,
            DateTime? toDate);
    }
}
