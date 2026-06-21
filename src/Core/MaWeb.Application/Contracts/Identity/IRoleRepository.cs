
using MaWeb.Domain.Entities.Identity;
using MaWeb.Application.Contracts.Persistence;

namespace MaWeb.Application.Contracts.Identity
{
    public interface IRoleRepository : IGenericRepository<Role>
    {
        Task<int> GetRoleByUserId(int userId);
        Task<bool> CheckPermission(int roleId, int permissionId); 
    }
}
