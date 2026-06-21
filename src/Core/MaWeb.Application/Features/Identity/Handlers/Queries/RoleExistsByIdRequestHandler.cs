
using MediatR;
using MaWeb.Application.Contracts.Identity;
using MaWeb.Application.Features.Identity.Requests.Queries;

namespace MaWeb.Application.Features.Identity.Handlers.Queries
{
    public class RoleExistsByIdRequestHandler :
         IRequestHandler<RoleExistsByIdRequest, bool>
    {
        private readonly IRoleRepository _roleRepository;

        public RoleExistsByIdRequestHandler(IRoleRepository roleRepository)
        {
            _roleRepository = roleRepository;
        }

        public async Task<bool> Handle(RoleExistsByIdRequest request, CancellationToken cancellationToken)
        {
            return await _roleRepository.ExistsById(request.Id);
        }
    }
}
