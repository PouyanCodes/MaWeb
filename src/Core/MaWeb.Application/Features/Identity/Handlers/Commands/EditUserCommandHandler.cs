
using MediatR;
using AutoMapper;
using MaWeb.Application.Exceptions;
using MaWeb.Domain.Entities.Identity;
using MaWeb.Application.Validators.Identity;
using MaWeb.Application.Contracts.Identity;
using MaWeb.Application.Features.Identity.Requests.Commands;

namespace MaWeb.Application.Features.Identity.Handlers.Commands
{
    public class EditUserCommandHandler :
      IRequestHandler<EditUserCommand, Unit>
    {
        private readonly IMapper _mapper;
        private readonly IUserRepository _userRepository;

        public EditUserCommandHandler(IMapper mapper, IUserRepository userRepository)
        {
            _mapper = mapper;
            _userRepository = userRepository;
        }

        public async Task<Unit> Handle(EditUserCommand request, CancellationToken cancellationToken)
        {
            var validator = new EditUserValidator();
            var validationResult = await validator.ValidateAsync(request.EditUserDTO);

            if (!validationResult.IsValid)
                throw new ValidationException(validationResult);

            var user = _mapper.Map<User>(request.EditUserDTO);
            await _userRepository.Update(user);
            return Unit.Value;
        }
    }
}
