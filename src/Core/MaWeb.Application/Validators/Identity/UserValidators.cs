
using FluentValidation;
using MaWeb.Application.DTOs.Identity;
using MaWeb.Application.Tools.Validators;
using MaWeb.Application.Validators.Common;

namespace MaWeb.Application.Validators.Identity
{

    // ---- Customizable based on the project ----

    public class BaseUserValidator : CustomValidator<BaseUserDTO>
    {
        public BaseUserValidator()
        {
            Include(new BaseValidator());

            // - - - -  Phone number - - - - 

            RuleFor(user => user.PhoneNumber)
                .NotEmpty().WithMessage(errorMessage.RequiredPhoneNumber);
                
            RuleFor(user => user.PhoneNumber)
                .Must(phone => TextValidator.IsValidIranMobile(phone)).WithMessage(errorMessage.RequiredPhoneNumber)
                .When(user => user.PhoneNumber != null);
        }
    }

    public class CreateUserValidator : CustomValidator<CreateUserDTO>
    {
        public CreateUserValidator()
        {
            Include(new BaseUserValidator());
        }
    }

    public class EditUserValidator : CustomValidator<EditUserDTO>
    {
        public EditUserValidator()
        {
            Include(new BaseUserValidator());
        }
    }
}
