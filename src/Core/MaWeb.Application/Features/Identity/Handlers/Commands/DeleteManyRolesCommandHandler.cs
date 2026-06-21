
using MediatR;
using MaWeb.Application.Contracts.Identity;
using MaWeb.Application.Features.Identity.Requests.Commands;

namespace MaWeb.Application.Features.Identity.Handlers.Commands
{
    public class DeleteManyRolesCommandHandler :
        IRequestHandler<DeleteManyRolesCommand>
    {
        private readonly IRoleRepository _roleRepository;

        public DeleteManyRolesCommandHandler(IRoleRepository roleRepository)
        {
            _roleRepository = roleRepository;
        }

        public async Task<Unit> Handle(DeleteManyRolesCommand request, CancellationToken cancellationToken)
        {
            await _roleRepository.DeleteMany(request.EntitiesId);
            return Unit.Value;
        }
    }
}
