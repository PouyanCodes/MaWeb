
using Microsoft.EntityFrameworkCore;
using MaWeb.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MaWeb.Persistence.Configurations.Entities
{
    public class PermissionConfiguration : IEntityTypeConfiguration<Permission>
    {
        public void Configure(EntityTypeBuilder<Permission> permission)
        {
            permission.HasData(

                new Permission
                {
                    Id = 1,
                    Title = "User Management",
                    CreateDate = DateTime.UtcNow,
                    IsDeleted = false
                },

                new Permission
                {
                    Id = 2,
                    Title = "Role Management",
                    CreateDate = DateTime.UtcNow,
                    IsDeleted = false
                },

                new Permission
                {
                    Id = 3,
                    Title = "Grouping Management",
                    CreateDate = DateTime.UtcNow,
                    IsDeleted = false
                },

                new Permission
                {
                    Id = 4,
                    Title = "Blog Management",
                    CreateDate = DateTime.UtcNow,
                    IsDeleted = false
                },
                
                new Permission
                {
                    Id = 5,
                    Title = "Shop Management",
                    CreateDate = DateTime.UtcNow,
                    IsDeleted = false
                });
        }
    }
}
