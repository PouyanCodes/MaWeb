
using MediatR;
using MaWeb.Application.DTOs.Identity;

namespace MaWeb.Application.Features.Identity.Requests.Commands
{
    public class CreateRoleCommand : IRequest<int>
    {
        public CreateRoleDTO CreateRoleDTO { get; set; }
    }

    public class EditRoleCommand : IRequest<Unit>
    {
        public EditRoleDTO EditRoleDTO { get; set; }
    }

    public class DeleteRoleByIdCommand : IRequest
    {
        public int Id { get; set; }
    }

    public class DeleteRolePermanentByIdCommand : IRequest
    {
        public int Id { get; set; }
    }

    public class DeleteRoleByEntityCommand : IRequest
    {
        public RoleDTO RoleDTO { get; set; }
    }

    public class DeleteRolePermanentByEntityCommand : IRequest
    {
        public RoleDTO RoleDTO { get; set; }
    }

    public class DeleteManyRolesCommand : IRequest
    {
        public IEnumerable<int> EntitiesId;
    }
}
