
using MediatR;
using MaWeb.Application.Contracts.Identity;
using MaWeb.Application.Features.Identity.Requests.Queries;

namespace MaWeb.Application.Features.Identity.Handlers.Queries
{
    public class CheckPermissionRequestHandler :
        IRequestHandler<CheckPermissionRequest, bool>
    {
        private readonly IRoleRepository _roleRepository;

        public CheckPermissionRequestHandler(IRoleRepository roleRepository)
        {
            _roleRepository = roleRepository;
        }

        public async Task<bool> Handle(CheckPermissionRequest request, CancellationToken cancellationToken)
        {
            return await _roleRepository.CheckPermission(request.RoleId, request.PermissionId);
        }
    }
}
