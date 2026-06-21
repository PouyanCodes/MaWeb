
using MaWeb.Application.DTOs.Common;

namespace MaWeb.Application.DTOs.Identity
{
    public class BaseUserDTO : BaseDTO
    {
        public string PhoneNumber { get; set; }
    }

    public class CreateUserDTO : BaseUserDTO
    {

    }

    public class UserDTO : BaseUserDTO
    {
        public int Id { get; set; }
    }

    public class EditUserDTO : BaseUserDTO
    {
        public int Id { get; set; }
    }
}
