
using Microsoft.EntityFrameworkCore;
using MaWeb.Domain.Entities.Identity;
using MaWeb.Application.Contracts.Identity;

namespace MaWeb.Persistence.Repositories.Identity
{
    public class UserRepository :
        GenericRepository<User>, IUserRepository
    {
        private readonly DataBaseContext _context;

        public UserRepository(DataBaseContext context) : base(context)
        {
            _context = context;
        }

        public async Task<User> GetUserByPhoneNumber(string phoneNumber)
        {
            return await _context.Users.SingleOrDefaultAsync(u => u.PhoneNumber == phoneNumber);
        }

        public async Task<bool> ExistsByPhoneNumber(string phoneNumber)
        {
            return await _context.Users.AnyAsync(u => u.PhoneNumber == phoneNumber);
        }
    }
}
