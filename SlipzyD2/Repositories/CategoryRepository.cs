using SlipzyD2.Data;
using SlipzyD2.Models;
using SlipzyD2.Repositories.Interfaces;

namespace SlipzyD2.Repositories
{
    public class CategoryRepository
        : Repository<Category>, ICategoryRepository
    {
        public CategoryRepository(IDbConnectionFactory factory)
            : base(factory, "dbo.Categories", "CategoryId")
        {
        }
    }
}