
using MaWeb.Domain.Entities.Common;

namespace MaWeb.Domain.Entities.Identity
{
    public class Role : BaseEntity
    {
        // Relations
        public ICollection<UserRole> UserRoles { get; set; }
    }
}
