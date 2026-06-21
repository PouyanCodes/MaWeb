
using MediatR;
using AutoMapper;
using MaWeb.Application.Exceptions;
using MaWeb.Domain.Entities.Identity;
using MaWeb.Application.Validators.Blog;
using MaWeb.Application.Contracts.Identity;
using MaWeb.Application.Validators.Identity;
using MaWeb.Application.Features.Identity.Requests.Commands;

namespace MaWeb.Application.Features.Identity.Handlers.Commands
{
    public class CreateRoleCommandHandler :
         IRequestHandler<CreateRoleCommand, int>
    {
        private readonly IMapper _mapper;
        private readonly IRoleRepository _roleRepository;

        public CreateRoleCommandHandler(IMapper mapper, IRoleRepository roleRepository)
        {
            _mapper = mapper;
            _roleRepository = roleRepository;
        }

        public async Task<int> Handle(CreateRoleCommand request, CancellationToken cancellationToken)
        {
            var validator = new CreateRoleValidator();
            var validationResult = await validator.ValidateAsync(request.CreateRoleDTO);

            if (!validationResult.IsValid)
                throw new ValidationException(validationResult);

            var role = _mapper.Map<Role>(request.CreateRoleDTO);
            return await _roleRepository.Add(role);
        }
    }
}
