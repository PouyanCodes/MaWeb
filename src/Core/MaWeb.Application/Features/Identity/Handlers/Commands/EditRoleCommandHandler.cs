
using MediatR;
using AutoMapper;
using MaWeb.Application.Exceptions;
using MaWeb.Domain.Entities.Identity;
using MaWeb.Application.Contracts.Identity;
using MaWeb.Application.Validators.Identity;
using MaWeb.Application.Features.Identity.Requests.Commands;

namespace MaWeb.Application.Features.Identity.Handlers.Commands
{
    public class EditRoleCommandHandler :
      IRequestHandler<EditRoleCommand, Unit>
    {
        private readonly IMapper _mapper;
        private readonly IRoleRepository _roleRepository;

        public EditRoleCommandHandler(IMapper mapper, IRoleRepository roleRepository)
        {
            _mapper = mapper;
            _roleRepository = roleRepository;
        }

        public async Task<Unit> Handle(EditRoleCommand request, CancellationToken cancellationToken)
        {
            var validator = new EditRoleValidator();
            var validationResult = await validator.ValidateAsync(request.EditRoleDTO);

            if (!validationResult.IsValid)
                throw new ValidationException(validationResult);

            var role = _mapper.Map<Role>(request.EditRoleDTO);
            await _roleRepository.Update(role);
            return Unit.Value;
        }
    }
}
