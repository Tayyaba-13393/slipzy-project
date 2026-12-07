
//using SlipzyD2.Models;

//namespace SlipzyD2.Repositories.Interfaces
//{
//    public interface ICategoryRepository
//    {
//        Task<IEnumerable<Category>> GetAllAsync();
//    }
//}
using SlipzyD2.Models;
using SlipzyD2.Repositories;

namespace SlipzyD2.Repositories.Interfaces
{
    public interface ICategoryRepository : IRepository<Category>
    {
    }
}