
using Microsoft.EntityFrameworkCore;
using MaWeb.Domain.Entities.Grouping;
using MaWeb.Application.Contracts.Persistence.Grouping;

namespace MaWeb.Persistence.Repositories.Grouping
{
    public class CategoryRepository :
        GenericRepository<Category>, ICategoryRepository
    {
        private readonly DataBaseContext _context;

        public CategoryRepository(DataBaseContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Category>> GetMainCategories()
        {
            return await _context.Categories.Where(c => c.ParentId == 0).ToListAsync();
        }

        public async Task<IEnumerable<Category>> GetSubCategories(int categoryId)
        {
            return await _context.Categories.Where(c => c.ParentId == categoryId).ToListAsync();
        }

        public async Task<IEnumerable<Category>> GetCategoriesByType(string categoryType)
        {
            return await _context.Categories.Where(c => c.CategoryType == categoryType).ToListAsync();
        }

        public async Task<bool> ExistsBySlug(string slug)
        {
            return await _context.Categories.AnyAsync(c => c.Slug == slug);
        }

        public async Task<bool> MatchIdWithSlug(int id , string slug)
        {
            return await _context.Categories.AnyAsync(c => c.Id == id && c.Slug == slug);
        }
    }
}
