
using MediatR;
using AutoMapper;
using MaWeb.Application.DTOs.Identity;
using MaWeb.Application.Contracts.Identity;
using MaWeb.Application.Features.Identity.Requests.Queries;

namespace MaWeb.Application.Features.Identity.Handlers.Queries
{
    public class GetRoleByIdRequestHandler :
        IRequestHandler<GetRoleByIdRequest, RoleDTO>
    {
        private readonly IMapper _mapper;
        private readonly IRoleRepository _roleRepository;

        public GetRoleByIdRequestHandler(IMapper mapper, IRoleRepository roleRepository)
        {
            _mapper = mapper;
            _roleRepository = roleRepository;
        }

        public async Task<RoleDTO> Handle(GetRoleByIdRequest request, CancellationToken cancellationToken)
        {
            var role = await _roleRepository.GetById(request.Id);
            return _mapper.Map<RoleDTO>(role);
        }
    }
}
