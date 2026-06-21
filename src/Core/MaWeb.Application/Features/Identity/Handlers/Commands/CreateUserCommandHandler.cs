
using MediatR;
using AutoMapper;
using MaWeb.Application.Exceptions;
using MaWeb.Domain.Entities.Identity;
using MaWeb.Application.Contracts.Identity;
using MaWeb.Application.Validators.Identity;
using MaWeb.Application.Features.Identity.Requests.Commands;

namespace MaWeb.Application.Features.Identity.Handlers.Commands
{
    public class CreateUserCommandHandler :
      IRequestHandler<CreateUserCommand, int>
    {
        private readonly IMapper _mapper;
        private readonly IUserRepository _userRepository;

        public CreateUserCommandHandler(IMapper mapper, IUserRepository userRepository)
        {
            _mapper = mapper;
            _userRepository = userRepository;
        }

        public async Task<int> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            var validator = new CreateUserValidator();
            var validationResult = await validator.ValidateAsync(request.CreateUserDTO);

            if (!validationResult.IsValid)
                throw new ValidationException(validationResult);

            var user = _mapper.Map<User>(request.CreateUserDTO);
            return await _userRepository.Add(user);
        }
    }
}
