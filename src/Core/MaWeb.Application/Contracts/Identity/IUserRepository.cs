
using MaWeb.Domain.Entities.Identity;
using MaWeb.Application.Contracts.Persistence;

namespace MaWeb.Application.Contracts.Identity
{
    public interface IUserRepository : IGenericRepository<User>
    {
        Task<User> GetUserByPhoneNumber(string phoneNumber);
        Task<bool> ExistsByPhoneNumber(string phoneNumber);
    }
}
