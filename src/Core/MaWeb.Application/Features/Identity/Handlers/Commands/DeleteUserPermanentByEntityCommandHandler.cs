
using MediatR;
using AutoMapper;
using MaWeb.Domain.Entities.Identity;
using MaWeb.Application.Contracts.Identity;
using MaWeb.Application.Features.Identity.Requests.Commands;

namespace MaWeb.Application.Features.Identity.Handlers.Commands
{
    public class DeleteUserPermanentByEntityCommandHandler :
        IRequestHandler<DeleteUserPermanentByEntityCommand>
    {
        private readonly IMapper _mapper;
        private readonly IUserRepository _userRepository;

        public DeleteUserPermanentByEntityCommandHandler(IMapper mapper, IUserRepository userRepository)
        {
            _mapper = mapper;
            _userRepository = userRepository;
        }

        public async Task<Unit> Handle(DeleteUserPermanentByEntityCommand request, CancellationToken cancellationToken)
        {
            var user = _mapper.Map<User>(request.UserDTO);
            await _userRepository.DeletePermanent(user);
            return Unit.Value;
        }
    }
}
