
using MediatR;
using MaWeb.Application.Contracts.Persistence.Blog;
using MaWeb.Application.Features.Blog.Requests.Queries;

namespace MaWeb.Application.Features.Blog.Handlers.Requests
{
    public class ArticleExistsByIdRequestHandler :
        IRequestHandler<ArticleExistsByIdRequest, bool>
    {
        private readonly IArticleRepository _articleRepository;

        public ArticleExistsByIdRequestHandler(IArticleRepository articleRepository)
        {
            _articleRepository = articleRepository;
        }

        public async Task<bool> Handle(ArticleExistsByIdRequest request, CancellationToken cancellationToken)
        {
            return await _articleRepository.ExistsById(request.Id);
        }
    }
}
