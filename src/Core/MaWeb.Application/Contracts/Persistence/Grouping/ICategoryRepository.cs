
using MaWeb.Domain.Entities.Grouping;

namespace MaWeb.Application.Contracts.Persistence.Grouping
{
    public interface ICategoryRepository : IGenericRepository<Category>
    {
        Task<IEnumerable<Category>> GetMainCategories();
        Task<IEnumerable<Category>> GetSubCategories(int categoryId);
        Task<IEnumerable<Category>> GetCategoriesByType(string categoryType);
        Task<bool> ExistsBySlug(string slug);
        Task<bool> MatchIdWithSlug(int id, string slug);
    }
}
