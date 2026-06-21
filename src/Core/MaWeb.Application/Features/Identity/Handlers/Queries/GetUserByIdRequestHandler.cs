
using MediatR;
using AutoMapper;
using MaWeb.Application.DTOs.Identity;
using MaWeb.Application.Contracts.Identity;
using MaWeb.Application.Features.Identity.Requests.Queries;

namespace MaWeb.Application.Features.Identity.Handlers.Queries
{
    public class GetUserByIdRequestHandler :
        IRequestHandler<GetUserByIdRequest, UserDTO>
    {
        private readonly IMapper _mapper;
        private readonly IUserRepository _userRepository;

        public GetUserByIdRequestHandler(IMapper mapper, IUserRepository userRepository)
        {
            _mapper = mapper;
            _userRepository = userRepository;
        }

        public async Task<UserDTO> Handle(GetUserByIdRequest request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetById(request.Id);
            return _mapper.Map<UserDTO>(user);
        }
    }
}
