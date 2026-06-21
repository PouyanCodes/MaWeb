
using MaWeb.Domain.Entities.Blog;

namespace MaWeb.Application.Contracts.Persistence.Blog
{
    public interface IArticleRepository : IContentRepository<Article>
    {
        Task AddCategoryToArticle(int articleId, int categoryId);
        Task AddCategoriesToArticle(int articleId, IEnumerable<int> categoryIds);
        Task<IEnumerable<Article>> GetArticlesByFilter(string filter = "", int? categoryId = null, int pageId = 1, int take = 5);
        Task<IEnumerable<Article>> GetByCategory(int categoryId);
        Task<IEnumerable<Article>> GetByCategory(string slug);
        Task<IEnumerable<int>> GetArticleCategories(int articleId);
        Task DeleteCategories(int categoryId);
        Task DeleteArticleCategories(int articleId);
        Task<bool> HasCategory(int articleId);
    }
}
