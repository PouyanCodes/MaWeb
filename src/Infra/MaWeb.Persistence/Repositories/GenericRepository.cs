
using MaWeb.Domain.Entities.Common;
using Microsoft.EntityFrameworkCore;
using MaWeb.Application.Contracts.Persistence;

namespace MaWeb.Persistence.Repositories
{
    public class GenericRepository<TEntity> :
        IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        private readonly DbSet<TEntity> _dbSet;
        private readonly DataBaseContext _context;

        public GenericRepository(DataBaseContext context)
        {
            _context = context;
            _dbSet = _context.Set<TEntity>();
        }

        public async Task<TEntity> GetById(int id)
        {
            return await _dbSet.FindAsync(id);
        }

        public async Task<IEnumerable<TEntity>> GetAll()
        {
            return await _dbSet.ToListAsync();
        }

        public async Task<int> Add(TEntity entity)
        {
            await _context.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity.Id;
        }

        public async Task Update(TEntity entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task Delete(TEntity entity)
        {
            entity.IsDeleted = true;
            await Update(entity);
        }

        public async Task Delete(int id)
        {
            var entity = await GetById(id);
            await Delete(entity);
        }

        public async Task DeleteMany(IEnumerable<int> entityIds)
        {
            foreach (var id in entityIds)
            {
                var entity = await GetById(id);
                entity.IsDeleted = true;
                _context.Entry(entity).State = EntityState.Modified;
            }

            await _context.SaveChangesAsync();
        }

        public async Task DeletePermanent(TEntity entity)
        {
            _dbSet.Remove(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeletePermanent(int id)
        {
            var entity = await GetById(id);
            await DeletePermanent(entity);
        }

        public async Task<bool> ExistsById(int id)
        {
            return await _dbSet.AnyAsync(e => e.Id == id);
        }
    }
}
