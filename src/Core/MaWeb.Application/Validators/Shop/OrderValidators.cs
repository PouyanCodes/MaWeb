
using FluentValidation;
using MaWeb.Application.DTOs.Shop;
using MaWeb.Application.Tools.Validators;
using MaWeb.Application.Validators.Common;

namespace MaWeb.Application.Validators.Shop
{

    // ---- Customizable based on the project ----

    public class BaseOrderValidator : CustomValidator<BaseOrderDTO>
    {
        public BaseOrderValidator()
        {
            Include(new BaseValidator());

            // - - - - Customer Id - - - -

            RuleFor(input => input.CustomerId)
                .GreaterThan(0).WithMessage(errorMessage.InvalidId);

            // - - - - City - - - -

            RuleFor(input => input.City)
                .NotEmpty().WithMessage(errorMessage.RequiredCity);                

            RuleFor(input => input.City)
                .Must(city => TextValidator.IsSafeText(city)).WithMessage(errorMessage.InvalidText)
                .When(input => input.City != null);

            // - - - - Region - - - -

            RuleFor(input => input.Region)
                .NotEmpty().WithMessage(errorMessage.RequiredRegion);

            RuleFor(input => input.Region)
                .Must(region => TextValidator.IsSafeText(region)).WithMessage(errorMessage.InvalidText)
                .When(input => input.Region != null);

            // - - - - Address - - - -

            RuleFor(input => input.Address)
                .NotEmpty().WithMessage(errorMessage.RequiredAddress);

            RuleFor(input => input.Address)
                .Must(address => TextValidator.IsSafeText(address)).WithMessage(errorMessage.InvalidText)
                .When(input => input.Address != null);

            // - - - - Postal code - - - -

            RuleFor(input => input.PostalCode)
                .NotEmpty().WithMessage(errorMessage.RequiredPostalCode);

            // - - - - Total amount - - - -

            RuleFor(input => input.TotalAmount)
               .GreaterThanOrEqualTo(0).WithMessage(errorMessage.InvalidPosNumber);

            // - - - - Order status - - - -

            RuleFor(input => input.OrderStatus)
               .GreaterThanOrEqualTo(0).WithMessage(errorMessage.InvalidPosNumber);

        }
    }

    public class CreateOrderValidator : CustomValidator<CreateOrderDTO>
    {
        public CreateOrderValidator()
        {
            Include(new BaseOrderValidator());
        }
    }

    public class EditOrderValidator : CustomValidator<EditOrderDTO>
    {
        public EditOrderValidator()
        {
            Include(new BaseOrderValidator());
        }
    }
}
