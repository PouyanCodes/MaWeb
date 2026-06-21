
using MediatR;
using MaWeb.Application.DTOs.Blog;

namespace MaWeb.Application.Features.Blog.Requests.Commands
{
    public class CreateArticleCommand : IRequest<int>
    {
        public CreateArticleDTO CreateArticleDTO { get; set; }
    }

    public class EditArticleCommand : IRequest<Unit>
    {
        public EditArticleDTO EditArticleDTO { get; set; }
    }

    public class DeleteArticleByIdCommand : IRequest
    {
        public int Id { get; set; }
    }

    public class DeleteArticlePermanentByIdCommand : IRequest
    {
        public int Id { get; set; }
    }

    public class DeleteArticleByEntityCommand : IRequest
    {
        public ArticleDTO ArticleDTO { get; set; }
    }

    public class DeleteArticlePermanentByEntityCommand : IRequest
    {
        public ArticleDTO ArticleDTO { get; set; }
    }

    public class DeleteManyArticlesCommand : IRequest
    {
        public IEnumerable<int> ArticlesId { get; set; }
    }

    public class AddCategoryToArticleCommand : IRequest
    {
        public int ArticleId { get; set; }
        public int CategoryId { get; set; }
    }

    public class AddCategoriesToArticleCommand : IRequest
    {
        public int ArticleId { get; set; }
        public IEnumerable<int> CategoryIds { get; set; }
    }

    public class DeleteCategoriesCommand : IRequest
    {
        public int CategoryId { get; set; }
    }

    public class DeleteArticleCategoriesCommand : IRequest
    {
        public int ArticleId { get; set; }
    }
}
