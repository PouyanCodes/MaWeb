
using MediatR;
using MaWeb.Application.Contracts.Identity;
using MaWeb.Application.Features.Identity.Requests.Commands;

namespace MaWeb.Application.Features.Identity.Handlers.Commands
{
    public class DeleteManyUsersCommandHandler :
        IRequestHandler<DeleteManyUsersCommand>
    {
        private readonly IUserRepository _userRepository;

        public DeleteManyUsersCommandHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<Unit> Handle(DeleteManyUsersCommand request, CancellationToken cancellationToken)
        {
            await _userRepository.DeleteMany(request.EntitiesId);
            return Unit.Value;
        }
    }
}
