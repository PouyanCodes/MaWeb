
using Microsoft.EntityFrameworkCore;
using MaWeb.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MaWeb.Persistence.Configurations.Entities
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> user)
        {
            user.HasData(
                new User
                {
                    Id = 1,
                    Title = "Pouyan Nabavi",
                    PhoneNumber = "09031602292",
                    CreateDate = DateTime.UtcNow,
                    Description = ".Net Programmer",
                    IsDeleted = false
                });
        }
    }
}
