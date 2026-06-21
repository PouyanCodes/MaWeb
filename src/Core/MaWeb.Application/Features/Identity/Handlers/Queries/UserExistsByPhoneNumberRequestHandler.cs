
using MediatR;
using MaWeb.Application.Contracts.Identity;
using MaWeb.Application.Features.Identity.Requests.Queries;

namespace MaWeb.Application.Features.Identity.Handlers.Queries
{
    public class UserExistsByPhoneNumberRequestHandler :
       IRequestHandler<UserExistsByPhoneNumberRequest, bool>
    {
        private readonly IUserRepository _userRepository;

        public UserExistsByPhoneNumberRequestHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<bool> Handle(UserExistsByPhoneNumberRequest request, CancellationToken cancellationToken)
        {
            return await _userRepository.ExistsByPhoneNumber(request.PhoneNumber);
        }
    }
}
