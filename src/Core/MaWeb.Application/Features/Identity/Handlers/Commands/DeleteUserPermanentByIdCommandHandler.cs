
using MediatR;
using AutoMapper;
using MaWeb.Application.Contracts.Identity;
using MaWeb.Application.Features.Identity.Requests.Commands;

namespace MaWeb.Application.Features.Identity.Handlers.Commands
{
    public class DeleteUserPermanentByIdCommandHandler :
        IRequestHandler<DeleteUserPermanentByIdCommand>
    {
        private readonly IMapper _mapper;
        private readonly IUserRepository _userRepository;

        public DeleteUserPermanentByIdCommandHandler(IMapper mapper, IUserRepository userRepository)
        {
            _mapper = mapper;
            _userRepository = userRepository;
        }

        public async Task<Unit> Handle(DeleteUserPermanentByIdCommand request, CancellationToken cancellationToken)
        {
            await _userRepository.DeletePermanent(request.Id);
            return Unit.Value;
        }
    }
}
