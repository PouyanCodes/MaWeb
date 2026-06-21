
using Microsoft.EntityFrameworkCore;
using MaWeb.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MaWeb.Persistence.Configurations.Entities
{
    public class RolePermissionConfiguration : IEntityTypeConfiguration<RolePermission>
    {
        public void Configure(EntityTypeBuilder<RolePermission> role_permission)
        {
            role_permission.HasData(

                new RolePermission
                {
                    Id = 1,
                    RoleId = 1,
                    PermissionId = 1,
                },

                new RolePermission
                {
                    Id = 2,
                    RoleId = 1,
                    PermissionId = 2,
                },

                new RolePermission
                {
                    Id = 3,
                    RoleId = 1,
                    PermissionId = 3,
                },

                new RolePermission
                {
                    Id = 4,
                    RoleId = 1,
                    PermissionId = 4,
                },
                
                new RolePermission
                {
                    Id = 5,
                    RoleId = 1,
                    PermissionId = 5,
                });
        }
    }
}
