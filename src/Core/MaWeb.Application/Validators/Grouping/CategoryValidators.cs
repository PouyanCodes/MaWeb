
using FluentValidation;
using MaWeb.Application.DTOs.Grouping;
using MaWeb.Application.Tools.Validators;
using MaWeb.Application.Validators.Common;

namespace MaWeb.Application.Validators.Grouping
{

    // ---- Customizable based on the project ----

    public class BaseCategoryValidator : CustomValidator<BaseCategoryDTO>
    {
        public BaseCategoryValidator()
        {
            Include(new BaseValidator());

            // - - - - Slug - - - -

            RuleFor(input => input.Slug)
                .NotEmpty().WithMessage(errorMessage.RequiredSlug)
                .MaximumLength(50).WithMessage(errorMessage.SlugMaxLengthExceeded(50));

            RuleFor(input => input.Slug)
                .Must(slug => TextValidator.IsValidSlug(slug)).WithMessage(errorMessage.InvalidSlug)
                .When(input => input.Slug != null);

            // - - - - Category type - - - -

            RuleFor(input => input.CategoryType).NotEmpty().WithMessage(errorMessage.RequiredCategoryType);

            RuleFor(input => input.CategoryType)
               .Must(categoryType => TextValidator.IsSafeText(categoryType)).WithMessage(errorMessage.InvalidText)
               .When(input => input.CategoryType != null);

            // - - - - Parent Id - - - -

            RuleFor(input => input.ParentId)
                .GreaterThanOrEqualTo(0).WithMessage(errorMessage.InvalidParentId);
        }
    }

    public class CreateCategoryValidator : CustomValidator<CreateCategoryDTO>
    {
        public CreateCategoryValidator()
        {
            Include(new BaseCategoryValidator());
        }
    }

    public class EditCategoryValidator : CustomValidator<EditCategoryDTO>
    {
        public EditCategoryValidator()
        {
            Include(new BaseCategoryValidator());
        }
    }
}
