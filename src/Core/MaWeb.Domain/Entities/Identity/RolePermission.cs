
using MaWeb.Domain.Entities.Common;

namespace MaWeb.Domain.Entities.Identity
{
    public class RolePermission : BaseId
    {
        public int RoleId { get; set; }
        public int PermissionId { get; set; }


        // Relations
        public Role Role { get; set; }
        public Permission Permission { get; set; }
    }
}
