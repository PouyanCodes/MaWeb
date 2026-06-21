
using MediatR;
using AutoMapper;
using MaWeb.Application.Contracts.Identity;
using MaWeb.Application.Features.Identity.Requests.Commands;

namespace MaWeb.Application.Features.Identity.Handlers.Commands
{
    public class DeleteRolePermanentByIdCommandHandler :
        IRequestHandler<DeleteRolePermanentByIdCommand>
    {
        private readonly IMapper _mapper;
        private readonly IRoleRepository _roleRepository;

        public DeleteRolePermanentByIdCommandHandler(IMapper mapper, IRoleRepository roleRepository)
        {
            _mapper = mapper;
            _roleRepository = roleRepository;
        }

        public async Task<Unit> Handle(DeleteRolePermanentByIdCommand request, CancellationToken cancellationToken)
        {
            await _roleRepository.DeletePermanent(request.Id);
            return Unit.Value;
        }
    }
}
