
using MaWeb.Application.DTOs.Common;

namespace MaWeb.Application.DTOs.Blog
{
    public class BaseArticleDTO : ContentDTO
    {
        public string? Introduction { get; set; }
        public string? Body { get; set; }
    }

    public class CreateArticleDTO : BaseArticleDTO
    {

    }

    public class ArticleDTO : BaseArticleDTO
    {
        public int Id { get; set; }
        public DateTime CreateDate { get; set; }
    }

    public class EditArticleDTO : BaseArticleDTO
    {
        public int Id { get; set; }
    }
}
