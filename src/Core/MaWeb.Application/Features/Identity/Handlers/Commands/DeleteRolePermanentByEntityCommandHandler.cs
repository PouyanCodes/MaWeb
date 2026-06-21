
using MediatR;
using AutoMapper;
using MaWeb.Domain.Entities.Identity;
using MaWeb.Application.Contracts.Identity;
using MaWeb.Application.Features.Identity.Requests.Commands;

namespace MaWeb.Application.Features.Identity.Handlers.Commands
{
    public class DeleteRolePermanentByEntityCommandHandler :
        IRequestHandler<DeleteRolePermanentByEntityCommand>
    {
        private readonly IMapper _mapper;
        private readonly IRoleRepository _roleRepository;

        public DeleteRolePermanentByEntityCommandHandler(IMapper mapper, IRoleRepository roleRepository)
        {
            _mapper = mapper;
            _roleRepository = roleRepository;
        }

        public async Task<Unit> Handle(DeleteRolePermanentByEntityCommand request, CancellationToken cancellationToken)
        {
            var role = _mapper.Map<Role>(request.RoleDTO);
            await _roleRepository.DeletePermanent(role);
            return Unit.Value;
        }
    }
}
