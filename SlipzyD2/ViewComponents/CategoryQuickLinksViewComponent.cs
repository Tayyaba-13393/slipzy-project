using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using SlipzyD2.Models;
using SlipzyD2.Repositories.Interfaces;

namespace SlipzyD2.ViewComponents
{
    public class CategoryQuickLinksViewComponent : ViewComponent
    {
        private readonly ICategoryRepository _repository;
        private readonly IMemoryCache _cache;

        public CategoryQuickLinksViewComponent(
            ICategoryRepository repository,
            IMemoryCache cache)
        {
            _repository = repository;
            _cache = cache;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var categories = await _cache.GetOrCreateAsync(
                "SlipzyCategories",
                async entry =>
                {
                    entry.AbsoluteExpirationRelativeToNow =
                        TimeSpan.FromMinutes(5);

                    var result = await _repository.GetAllAsync();

                    return result.ToList();
                });

            return View(categories ?? new List<Category>());
        }
    }
}