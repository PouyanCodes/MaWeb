
using MaWeb.Domain.Entities.Common;

namespace MaWeb.Application.Contracts.Persistence
{
    public interface IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        Task<TEntity> GetById(int id);
        Task<IEnumerable<TEntity>> GetAll();
        Task<int> Add(TEntity entity);
        Task Update(TEntity entity);
        Task Delete(TEntity entity);
        Task Delete(int id);
        Task DeleteMany(IEnumerable<int> entityIds);
        Task DeletePermanent(TEntity entity);
        Task DeletePermanent(int id);
        Task<bool> ExistsById(int id);
    }
}