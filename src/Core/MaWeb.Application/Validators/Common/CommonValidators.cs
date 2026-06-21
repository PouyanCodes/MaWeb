
using FluentValidation;
using MaWeb.Application.DTOs.Common;
using MaWeb.Application.Tools.Validators;

namespace MaWeb.Application.Validators.Common
{

    // ---- Customizable based on the project ----

    public class BaseValidator : CustomValidator<BaseDTO>
    {
        public BaseValidator()
        {
            // - - - -  Title - - - - 

            RuleFor(input => input.Title)
                .NotEmpty().WithMessage(errorMessage.RequiredTitle)
                .MaximumLength(100).WithMessage(errorMessage.TitleMaxLengthExceeded(100));

            RuleFor(input => input.Title)
                .Must(title => TextValidator.IsSafeText(title)).WithMessage(errorMessage.InvalidText)
                .When(input => input.Title != null);

            // - - - - Description - - - -

            RuleFor(input => input.Description)
                .Must(description => TextValidator.IsSafeText(description)).WithMessage(errorMessage.InvalidText)
                .When(input => !string.IsNullOrEmpty(input.Description));
        }
    }

    public class ContentValidator : CustomValidator<ContentDTO>
    {
        public ContentValidator()
        {
            Include(new BaseValidator());

            // - - - - URL - - - -

            RuleFor(input => input.Url)
                .NotEmpty().WithMessage(errorMessage.RequiredUrl)
                .MaximumLength(50).WithMessage(errorMessage.UrlMaxLengthExceeded(50));

            // For better SEO , only English characters are allowed

            RuleFor(input => input.Url)
                .Must(Url => TextValidator.IsValidSlug(Url)).WithMessage(errorMessage.InvalidUrl)
                .When(input => input.Url != null);

            // - - - - OwnerId - - - -

            RuleFor(input => input.OwnerId)
                .GreaterThan(0).WithMessage(errorMessage.InvalidOwnerId);

            // - - - - Poster name - - - -

            RuleFor(input=>input.Poster).NotEmpty().WithMessage(errorMessage.RequiredPosterName);

            RuleFor(input => input.Poster)
               .Must(poster => TextValidator.IsSafeText(poster)).WithMessage(errorMessage.InvalidPosterName)
               .When(input => input.Poster != null);

            // - - - - Owner type - - - -

            RuleFor(input => input.OwnerType).NotEmpty().WithMessage(errorMessage.RequiredOwnerType);

            RuleFor(input => input.OwnerType)
               .Must(ownerType => TextValidator.IsSafeText(ownerType)).WithMessage(errorMessage.InvalidText)
               .When(input => input.OwnerType != null);
        }
    }
}
