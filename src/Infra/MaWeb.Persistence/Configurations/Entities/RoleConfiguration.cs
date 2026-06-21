
using Microsoft.EntityFrameworkCore;
using MaWeb.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MaWeb.Persistence.Configurations.Entities
{
    public class RoleConfiguration : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> role)
        {
            role.HasData(
                new Role
                {
                    Id = 1,
                    Title = "Administrator",
                    CreateDate = DateTime.UtcNow,
                    Description = "Access to all",
                    IsDeleted = false
                });
        }
    }
}
