
using MediatR;
using AutoMapper;
using MaWeb.Application.DTOs.Identity;
using MaWeb.Application.Contracts.Identity;
using MaWeb.Application.Features.Identity.Requests.Queries;

namespace MaWeb.Application.Features.Identity.Handlers.Queries
{
    public class GetUsersRequestHandler :
        IRequestHandler<GetUsersRequest, IEnumerable<UserDTO>>
    {
        private readonly IMapper _mapper;
        private readonly IUserRepository _userRepository;

        public GetUsersRequestHandler(IMapper mapper, IUserRepository userRepository)
        {
            _mapper = mapper;
            _userRepository = userRepository;
        }

        public async Task<IEnumerable<UserDTO>> Handle(GetUsersRequest request, CancellationToken cancellationToken)
        {
            var users = await _userRepository.GetAll();
            return _mapper.Map<IEnumerable<UserDTO>>(users);
        }
    }
}
