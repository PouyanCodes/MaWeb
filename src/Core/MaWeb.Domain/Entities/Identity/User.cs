
using MaWeb.Domain.Entities.Blog;
using MaWeb.Domain.Entities.Common;

namespace MaWeb.Domain.Entities.Identity
{
    public class User : BaseEntity
    {
        // In this entity , we consider 'Fullname' instead of the 'Title'

        public string PhoneNumber { get; set; }

        #region Relations

        // Roles
        public ICollection<UserRole> UserRoles { get; set; }


        // Article owner
        public ICollection<Article> Articles { get; set; }

        #endregion
    }
}
