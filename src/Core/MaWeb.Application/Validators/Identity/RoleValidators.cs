
using MaWeb.Application.DTOs.Identity;
using MaWeb.Application.Validators.Common;

namespace MaWeb.Application.Validators.Identity
{

    // ---- Customizable based on the project ----

    public class BaseRoleValidator : CustomValidator<BaseRoleDTO>
    {
        public BaseRoleValidator()
        {
            Include(new BaseValidator());
        }
    }

    public class CreateRoleValidator : CustomValidator<CreateRoleDTO>
    {
        public CreateRoleValidator()
        {
            Include(new BaseRoleValidator());
        }
    }

    public class EditRoleValidator : CustomValidator<EditRoleDTO>
    {
        public EditRoleValidator()
        {
            Include(new BaseRoleValidator());
        }
    }
}
