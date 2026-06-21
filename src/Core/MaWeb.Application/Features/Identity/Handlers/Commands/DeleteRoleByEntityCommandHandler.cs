
using MediatR;
using AutoMapper;
using MaWeb.Domain.Entities.Identity;
using MaWeb.Application.Contracts.Identity;
using MaWeb.Application.Features.Identity.Requests.Commands;

namespace MaWeb.Application.Features.Identity.Handlers.Commands
{
    public class DeleteRoleByEntityCommandHandler :
        IRequestHandler<DeleteRoleByEntityCommand>
    {
        private readonly IMapper _mapper;
        private readonly IRoleRepository _roleRepository;

        public DeleteRoleByEntityCommandHandler(IMapper mapper, IRoleRepository roleRepository)
        {
            _mapper = mapper;
            _roleRepository = roleRepository;
        }

        public async Task<Unit> Handle(DeleteRoleByEntityCommand request, CancellationToken cancellationToken)
        {
            var role = _mapper.Map<Role>(request.RoleDTO);
            await _roleRepository.Delete(role);
            return Unit.Value;
        }
    }
}
