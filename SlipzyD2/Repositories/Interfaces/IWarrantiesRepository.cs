
using SlipzyD2.Models;

namespace SlipzyD2.Repositories.Interfaces
{
    public interface IWarrantiesRepository
    {
        Task<IEnumerable<WarrantyRecord>> GetWarrantyRecordsAsync(
            string userId);
    }
}
