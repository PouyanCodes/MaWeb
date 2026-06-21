
using MediatR;
using MaWeb.Application.Contracts.Persistence.Blog;
using MaWeb.Application.Features.Blog.Requests.Queries;

namespace MaWeb.Application.Features.Blog.Handlers.Requests
{
    public class HasCategoryRequestHandler : 
        IRequestHandler<HasCategoryRequest, bool>
    {
        private readonly IArticleRepository _articleRepository;

        public HasCategoryRequestHandler(IArticleRepository articleRepository)
        {
            _articleRepository = articleRepository;
        }

        public Task<bool> Handle(HasCategoryRequest request, CancellationToken cancellationToken)
        {
            return _articleRepository.HasCategory(request.ArticleId);
        }
    }
}
