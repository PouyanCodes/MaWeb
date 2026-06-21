
using MediatR;
using MaWeb.Application.Contracts.Persistence.Blog;
using MaWeb.Application.Features.Blog.Requests.Queries;

namespace MaWeb.Application.Features.Blog.Handlers.Requests
{
    public class MatchIdWithUrlRequestHandler :
        IRequestHandler<MatchIdWithUrlRequest, bool>
    {
        private readonly IArticleRepository _articleRepository;

        public MatchIdWithUrlRequestHandler(IArticleRepository articleRepository)
        {
            _articleRepository = articleRepository;
        }

        public async Task<bool> Handle(MatchIdWithUrlRequest request, CancellationToken cancellationToken)
        {
            return await _articleRepository.MatchIdWithUrl(request.Id, request.Url);
        }
    }
}
