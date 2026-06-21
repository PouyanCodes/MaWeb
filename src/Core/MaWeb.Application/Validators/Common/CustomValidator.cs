
using FluentValidation;

namespace MaWeb.Application.Validators.Common
{
    public abstract class CustomValidator<T> : AbstractValidator<T>
    {
        // ---- Customizable based on the project ----

        public IValidationErrorMessages errorMessage = new EnglishValidationErrorMessages();
    }
}
