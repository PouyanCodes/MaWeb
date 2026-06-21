
using MediatR;
using MaWeb.Application.Contracts.Persistence.Blog;
using MaWeb.Application.Features.Blog.Requests.Queries;

namespace MaWeb.Application.Features.Blog.Handlers.Requests
{
    public class CheckArticleOwnerRequestHandler :
        IRequestHandler<CheckArticleOwnerRequest, bool>
    {
        private readonly IArticleRepository _articleRepository;

        public CheckArticleOwnerRequestHandler(IArticleRepository articleRepository)
        {
            _articleRepository = articleRepository;
        }

        public async Task<bool> Handle(CheckArticleOwnerRequest request, CancellationToken cancellationToken)
        {
            return await _articleRepository.CheckContentOwner(request.ArticleId, request.OwnerId);
        }
    }
}
