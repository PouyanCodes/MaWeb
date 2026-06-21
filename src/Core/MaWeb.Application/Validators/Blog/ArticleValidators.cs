
using MaWeb.Application.DTOs.Blog;
using MaWeb.Application.Validators.Common;

namespace MaWeb.Application.Validators.Blog
{

    // ---- Customizable based on the project ----

    public class BaseArticleValidator : CustomValidator<BaseArticleDTO>
    {
        public BaseArticleValidator()
        {
            Include(new ContentValidator());
        }
    }

    public class CreateArticleValidator : CustomValidator<CreateArticleDTO>
    {
        public CreateArticleValidator()
        {
            Include(new BaseArticleValidator());
        }
    }

    public class EditArticleValidator : CustomValidator<EditArticleDTO>
    {
        public EditArticleValidator()
        {
            Include(new BaseArticleValidator());
        }
    }
}
