
using MediatR;
using MaWeb.Application.Contracts.Identity;
using MaWeb.Application.Features.Identity.Requests.Queries;

namespace MaWeb.Application.Features.Identity.Handlers.Queries
{
    public class GetRoleByUserIdRequestHandler :
        IRequestHandler<GetRoleByUserIdRequest, int>
    {
        private readonly IRoleRepository _roleRepository;

        public GetRoleByUserIdRequestHandler(IRoleRepository roleRepository)
        {
            _roleRepository = roleRepository;
        }

        public async Task<int> Handle(GetRoleByUserIdRequest request, CancellationToken cancellationToken)
        {
            return await _roleRepository.GetRoleByUserId(request.UserId);
        }
    }
}
