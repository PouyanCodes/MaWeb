
using MaWeb.Domain.Entities.Common;

namespace MaWeb.Domain.Entities.Identity
{
    public class Permission : BaseEntity
    {
        // Relations
        public ICollection<RolePermission> RolePermissions { get; set; }
    }
}
