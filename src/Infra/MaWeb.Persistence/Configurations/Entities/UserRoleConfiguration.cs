
using Microsoft.EntityFrameworkCore;
using MaWeb.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MaWeb.Persistence.Configurations.Entities
{
    public class UserRoleConfiguration : IEntityTypeConfiguration<UserRole>
    {
        public void Configure(EntityTypeBuilder<UserRole> user_role)
        {
            user_role.HasData(
                new UserRole
                {
                    Id = 1,
                    UserId = 1,
                    RoleId = 1
                });
        }
    }
}
