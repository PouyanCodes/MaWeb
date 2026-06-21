
using MaWeb.Domain.Entities.Common;
using Microsoft.EntityFrameworkCore;
using MaWeb.Application.Contracts.Persistence;

namespace MaWeb.Persistence.Repositories
{
    public class ContentRepository<TEntity> :
        GenericRepository<TEntity>, IContentRepository<TEntity>
        where TEntity : ContentEntity
    {
        private readonly DbSet<TEntity> _dbSet;
        private readonly DataBaseContext _context;

        public ContentRepository(DataBaseContext context) : base(context)
        {
            _context = context;
            _dbSet = _context.Set<TEntity>();
        }

        public async Task<TEntity> GetByUrl(string url)
        {
            return await _dbSet.SingleOrDefaultAsync(entity => entity.Url == url);
        }   

        public async Task<IEnumerable<TEntity>> GetOwnerContents(int ownerId, int count = 0)
        {
            if (count == 0)
                return await _dbSet.Where(c => c.OwnerId == ownerId).ToListAsync();
            else
                return await _dbSet.Where(c => c.OwnerId == ownerId).Take(count).ToListAsync();
        }

        public async Task<bool> CheckContentOwner(int contentId, int ownerId)
        {
            return await _dbSet.AnyAsync(c => c.Id == contentId && c.OwnerId == ownerId);
        }

        public async Task<bool> ExistsByUrl(string url)
        {
            return await _dbSet.AnyAsync(c => c.Url == url);
        }

        public async Task<bool> MatchIdWithUrl(int id, string url)
        {
            return await _dbSet.AnyAsync(c => c.Id == id && c.Url == url);
        }
    }
}
