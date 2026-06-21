
using MaWeb.Domain.Entities.Common;

namespace MaWeb.Domain.Entities.Identity
{
    public class UserRole : BaseId
    {
        public int UserId { get; set; }
        public int RoleId { get; set; }


        // Relations
        public  User User { get; set; }
        public  Role Role { get; set; }  
    }
}
