
using FluentValidation;
using MaWeb.Application.DTOs.Shop;
using MaWeb.Application.Validators.Common;

namespace MaWeb.Application.Validators.Shop
{

    // ---- Customizable based on the project ----

    public class BaseProductValidator : CustomValidator<BaseProductDTO>
    {
        public BaseProductValidator()
        {
            Include(new ContentValidator());

            // - - - - Price - - - -

            RuleFor(input => input.Price)
               .GreaterThanOrEqualTo(0).WithMessage(errorMessage.InvalidPrice);

            // - - - - Discount - - - -

            RuleFor(input => input.Discount)
               .GreaterThanOrEqualTo(0).WithMessage(errorMessage.InvalidDiscount);

            RuleFor(input => input.Price)
                .GreaterThan(input => input.Discount)
                .When(input => input.Discount > 0).WithMessage(errorMessage.DiscountMustLessThanPrice);
        }
    }

    public class CreateProductValidator : CustomValidator<CreateProductDTO>
    {
        public CreateProductValidator()
        {
            Include(new BaseProductValidator());
        }
    }

    public class EditProductValidator : CustomValidator<EditProductDTO>
    {
        public EditProductValidator()
        {
            Include(new BaseProductValidator());
        }
    }
}
