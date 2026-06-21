
using MaWeb.Domain.Entities.Blog;
using Microsoft.EntityFrameworkCore;
using MaWeb.Application.Contracts.Persistence.Blog;

namespace MaWeb.Persistence.Repositories.Blog
{
    public class ArticleRepository :
        ContentRepository<Article>, IArticleRepository
    {
        private readonly DataBaseContext _context;

        public ArticleRepository(DataBaseContext context) : base(context)
        {
            _context = context;
        }

        public async Task AddCategoryToArticle(int articleId, int categoryId)
        {
            var articleCategory = new ArticleCategory()
            {
                ArticleId = articleId,
                CategoryId = categoryId
            };

            await _context.ArticleCategories.AddAsync(articleCategory);
            await _context.SaveChangesAsync();
        }

        public async Task AddCategoriesToArticle(int articleId, IEnumerable<int> categoryIds)
        {
            var articleCategories = categoryIds.Select(categoryId => new ArticleCategory
            {
                ArticleId = articleId,
                CategoryId = categoryId
            }).ToList();

            await _context.ArticleCategories.AddRangeAsync(articleCategories);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Article>> GetArticlesByFilter(string filter = "", int? categoryId = null, int pageId = 1, int take = 5)
        {
            pageId = Math.Max(1, pageId);
            take = Math.Max(5, take);

            var query = _context.Articles.Where(a => a.IsVisible && (string.IsNullOrEmpty(filter) || a.Title.Contains(filter)) &&
                           (!categoryId.HasValue || a.ArticleCategories.Any(ac => ac.CategoryId == categoryId)))

                  .OrderByDescending(a => a.CreateDate)
                  .Skip((pageId - 1) * take)
                  .Take(take);

            return await query.ToListAsync();
        }

        public async Task<IEnumerable<Article>> GetByCategoryAsync(int categoryId)
        {
            var articleIds = await _context.ArticleCategories
                .Where(a => a.CategoryId == categoryId)
                .Select(a => a.ArticleId)
                .ToListAsync();

            var articles = new List<Article>();

            foreach (var articleId in articleIds)
            {
                var article = await GetById(articleId);
                articles.Add(article);
            }

            return articles;
        }

        public async Task<IEnumerable<Article>> GetByCategory(int categoryId)
        {
            return await _context.Articles
                    .Where(a => a.ArticleCategories
                    .Any(ac => ac.Category.Id == categoryId)).ToListAsync();
        }

        public async Task<IEnumerable<Article>> GetByCategory(string slug)
        {
            return await _context.Articles
                     .Where(a => a.ArticleCategories
                     .Any(ac => ac.Category.Slug == slug)).ToListAsync();
        }

        public async Task<IEnumerable<int>> GetArticleCategories(int articleId)
        {
            return await _context.ArticleCategories
                .Where(c => c.ArticleId == articleId)
                .Select(c => c.CategoryId).ToListAsync();
        }

        public async Task DeleteCategories(int categoryId)
        {
            var categories = await _context.ArticleCategories
                .Where(c => c.CategoryId == categoryId).ToListAsync();

            _context.ArticleCategories.RemoveRange(categories);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteArticleCategories(int articleId)
        {
            var categories = await _context.ArticleCategories
                .Where(c => c.ArticleId == articleId).ToListAsync();

            _context.ArticleCategories.RemoveRange(categories);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> HasCategory(int articleId)
        {
            return await _context.ArticleCategories
            .AnyAsync(ac => ac.ArticleId == articleId);
        }
    }
}
