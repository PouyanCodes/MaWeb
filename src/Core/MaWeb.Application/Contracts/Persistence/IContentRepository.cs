
using MaWeb.Domain.Entities.Common;

namespace MaWeb.Application.Contracts.Persistence
{
    public interface IContentRepository<TEntity> :
        IGenericRepository<TEntity> where TEntity : ContentEntity
    {
        Task<TEntity> GetByUrl(string url);
        Task<IEnumerable<TEntity>> GetOwnerContents(int ownerId, int count = 0);
        Task<bool> CheckContentOwner(int contentId, int ownerId);
        Task<bool> ExistsByUrl(string url);
        Task<bool> MatchIdWithUrl(int id, string url);
    }
}
