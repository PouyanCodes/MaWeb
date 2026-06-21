
using MediatR;
using MaWeb.Application.Contracts.Persistence.Blog;
using MaWeb.Application.Features.Blog.Requests.Queries;

namespace MaWeb.Application.Features.Blog.Handlers.Requests
{
    public class ArticleExistsByUrlRequestHandler :
        IRequestHandler<ArticleExistsByUrlRequest, bool>
    {
        private readonly IArticleRepository _articleRepository;

        public ArticleExistsByUrlRequestHandler(IArticleRepository articleRepository)
        {
            _articleRepository = articleRepository;
        }

        public async Task<bool> Handle(ArticleExistsByUrlRequest request, CancellationToken cancellationToken)
        {
            return await _articleRepository.ExistsByUrl(request.Url);
        }
    }
}
