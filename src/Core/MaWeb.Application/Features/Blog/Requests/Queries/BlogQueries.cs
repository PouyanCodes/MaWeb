
using MediatR;
using MaWeb.Application.DTOs.Blog;

namespace MaWeb.Application.Features.Blog.Requests.Queries
{
    public class GetArticleByIdRequest : IRequest<ArticleDTO>
    {
        public int Id { get; set; }
    }

    public class GetArticleByUrlRequest : IRequest<ArticleDTO>
    {
        public string Url { get; set; }
    }

    public class GetArticlesRequest : IRequest<IEnumerable<ArticleDTO>>
    {

    }

    public class GetArticlesByFilterRequest : IRequest<IEnumerable<ArticleDTO>>
    {
        public string Filter { get; set; }
        public int? CategoryId { get; set; }
        public int Page { get; set; }
        public int Take { get; set; }
    }

    public class GetArticlesByCategoryIdRequest : IRequest<IEnumerable<ArticleDTO>>
    {
        public int CategoryId { get; set; }
    }

    public class GetArticlesByCategorySlugRequest : IRequest<IEnumerable<ArticleDTO>>
    {
        public string Slug { get; set; }
    }

    public class GetArticleCategoriesRequest : IRequest<IEnumerable<int>>
    {
        public int ArticleId { get; set; }
    }

    public class GetOwnerArticlesRequest : IRequest<IEnumerable<ArticleDTO>>
    {
        public int OwnerId { get; set; }
        public int Count { get; set; }
    }

    public class CheckArticleOwnerRequest : IRequest<bool>
    {
        public int OwnerId { get; set; }
        public int ArticleId { get; set; }
    }

    public class ArticleExistsByIdRequest : IRequest<bool>
    {
        public int Id { get; set; }
    }

    public class ArticleExistsByUrlRequest : IRequest<bool>
    {
        public string Url { get; set; }
    }

    public class HasCategoryRequest : IRequest<bool>
    {
        public int ArticleId { get; set; }
    }

    public class MatchIdWithUrlRequest : IRequest<bool>
    {
        public int Id { get; set; }
        public string Url { get; set; }
    }
}
