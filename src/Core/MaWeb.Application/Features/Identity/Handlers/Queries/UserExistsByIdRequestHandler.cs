
using MediatR;
using MaWeb.Application.Contracts.Identity;
using MaWeb.Application.Features.Identity.Requests.Queries;

namespace MaWeb.Application.Features.Identity.Handlers.Queries
{
    public class UserExistsByIdRequestHandler :
        IRequestHandler<UserExistsByIdRequest, bool>
    {
        private readonly IUserRepository _userRepository;

        public UserExistsByIdRequestHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<bool> Handle(UserExistsByIdRequest request, CancellationToken cancellationToken)
        {
            return await _userRepository.ExistsById(request.Id);
        }
    }
}
