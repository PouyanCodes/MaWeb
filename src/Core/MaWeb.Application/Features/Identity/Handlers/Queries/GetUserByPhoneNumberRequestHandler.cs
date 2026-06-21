
using MediatR;
using AutoMapper;
using MaWeb.Application.DTOs.Identity;
using MaWeb.Application.Contracts.Identity;
using MaWeb.Application.Features.Identity.Requests.Queries;

namespace MaWeb.Application.Features.Identity.Handlers.Queries
{
    public class GetUserByPhoneNumberRequestHandler :
        IRequestHandler<GetUserByPhoneNumberRequest, UserDTO>
    {
        private readonly IMapper _mapper;
        private readonly IUserRepository _userRepository;

        public GetUserByPhoneNumberRequestHandler(IMapper mapper, IUserRepository userRepository)
        {
            _mapper = mapper;
            _userRepository = userRepository;
        }

        public async Task<UserDTO> Handle(GetUserByPhoneNumberRequest request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetUserByPhoneNumber(request.PhoneNumber);
            return _mapper.Map<UserDTO>(user);
        }
    }
}
