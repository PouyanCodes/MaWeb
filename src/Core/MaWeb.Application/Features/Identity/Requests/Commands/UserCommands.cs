
using MediatR;
using MaWeb.Application.DTOs.Identity;

namespace MaWeb.Application.Features.Identity.Requests.Commands
{
    public class CreateUserCommand : IRequest<int>
    {
        public CreateUserDTO CreateUserDTO { get; set; }
    }

    public class EditUserCommand : IRequest<Unit>
    {
        public EditUserDTO EditUserDTO { get; set; }
    }

    public class DeleteUserByIdCommand : IRequest
    {
        public int Id { get; set; }
    }

    public class DeleteUserPermanentByIdCommand : IRequest
    {
        public int Id { get; set; }
    }

    public class DeleteUserByEntityCommand : IRequest
    {
        public UserDTO UserDTO { get; set; }
    }

    public class DeleteUserPermanentByEntityCommand : IRequest
    {
        public UserDTO UserDTO { get; set; }
    }

    public class DeleteManyUsersCommand : IRequest
    {
        public IEnumerable<int> EntitiesId;
    }
}
