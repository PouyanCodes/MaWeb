
using MediatR;
using AutoMapper;
using MaWeb.Application.DTOs.Identity;
using MaWeb.Application.Contracts.Identity;
using MaWeb.Application.Features.Identity.Requests.Queries;

namespace MaWeb.Application.Features.Identity.Handlers.Queries
{
    public class GetRolesRequestHandler :
        IRequestHandler<GetRolesRequest, IEnumerable<RoleDTO>>
    {
        private readonly IMapper _mapper;
        private readonly IRoleRepository _roleRepository;

        public GetRolesRequestHandler(IMapper mapper, IRoleRepository roleRepository)
        {
            _mapper = mapper;
            _roleRepository = roleRepository;
        }

        public async Task<IEnumerable<RoleDTO>> Handle(GetRolesRequest request, CancellationToken cancellationToken)
        {
            var roles = await _roleRepository.GetAll();
            return _mapper.Map<IEnumerable<RoleDTO>>(roles);
        }
    }
}
