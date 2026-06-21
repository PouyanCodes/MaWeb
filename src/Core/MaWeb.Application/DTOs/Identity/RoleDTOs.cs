
using MaWeb.Application.DTOs.Common;

namespace MaWeb.Application.DTOs.Identity
{
    public class BaseRoleDTO : BaseDTO
    {

    }
    public class CreateRoleDTO : BaseRoleDTO
    {
        
    }

    public class RoleDTO : BaseRoleDTO
    {
        public int Id { get; set; }
    }

    public class EditRoleDTO : BaseRoleDTO
    {
        public int Id { get; set; }
    }
}
