
using MediatR;
using MaWeb.Application.Contracts.Persistence.Blog;
using MaWeb.Application.Features.Blog.Requests.Queries;

namespace MaWeb.Application.Features.Blog.Handlers.Requests
{
    public class GetArticleCategoriesRequestHandler :
    IRequestHandler<GetArticleCategoriesRequest, IEnumerable<int>>
    {
        private readonly IArticleRepository _articleRepository;

        public GetArticleCategoriesRequestHandler(IArticleRepository articleRepository)
        {
            _articleRepository = articleRepository;
        }

        public async Task<IEnumerable<int>> Handle(GetArticleCategoriesRequest request, CancellationToken cancellationToken)
        {
            return await _articleRepository.GetArticleCategories(request.ArticleId);
        }
    }
}
