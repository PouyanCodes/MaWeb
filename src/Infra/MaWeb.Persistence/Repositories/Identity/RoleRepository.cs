
using Microsoft.EntityFrameworkCore;
using MaWeb.Domain.Entities.Identity;
using MaWeb.Application.Contracts.Identity;

namespace MaWeb.Persistence.Repositories.Identity
{
    public class RoleRepository :
        GenericRepository<Role>, IRoleRepository
    {
        private readonly DataBaseContext _context;

        public RoleRepository(DataBaseContext context) : base(context)
        {
            _context = context;
        }

        public async Task<int> GetRoleByUserId(int userId)
        {
            return (await _context.UserRoles.SingleOrDefaultAsync(u => u.UserId == userId)).RoleId;
        }

        public async Task<bool> CheckPermission(int roleId, int permissionId)
        {
            return await _context.RolePermissions
                 .AnyAsync(r => r.RoleId == roleId && r.PermissionId == permissionId);
        }
    }
}
