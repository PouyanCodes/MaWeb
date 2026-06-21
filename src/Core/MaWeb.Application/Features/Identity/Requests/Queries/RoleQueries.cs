
using MediatR;
using MaWeb.Application.DTOs.Identity;

namespace MaWeb.Application.Features.Identity.Requests.Queries
{
    public class GetRoleByIdRequest : IRequest<RoleDTO>
    {
        public int Id { get; set; }
    }

    public class GetRolesRequest : IRequest<IEnumerable<RoleDTO>>
    {

    }

    public class RoleExistsByIdRequest : IRequest<bool>
    {
        public int Id { get; set; }
    }

    public class GetRoleByUserIdRequest:IRequest<int>
    {
        public int UserId { get; set; }
    }

    public class CheckPermissionRequest : IRequest<bool>
    {
        public int RoleId { get; set; }
        public int PermissionId { get; set; }
    }
}
