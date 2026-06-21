
using MediatR;
using AutoMapper;
using MaWeb.Application.Contracts.Identity;
using MaWeb.Application.Features.Identity.Requests.Commands;

namespace MaWeb.Application.Features.Identity.Handlers.Commands
{
    public class DeleteRoleByIdCommandHandler :
        IRequestHandler<DeleteRoleByIdCommand>
    {
        private readonly IMapper _mapper;
        private readonly IRoleRepository _roleRepository;

        public DeleteRoleByIdCommandHandler(IMapper mapper, IRoleRepository roleRepository)
        {
            _mapper = mapper;
            _roleRepository = roleRepository;
        }

        public async Task<Unit> Handle(DeleteRoleByIdCommand request, CancellationToken cancellationToken)
        {
            await _roleRepository.Delete(request.Id);
            return Unit.Value;
        }
    }
}
