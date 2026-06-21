
using MediatR;
using MaWeb.Application.Contracts.Persistence.Blog;
using MaWeb.Application.Features.Blog.Requests.Commands;

namespace MaWeb.Application.Features.Blog.Handlers.Commands
{
    public class DeleteArticleCategoriesCommandHandler :
        IRequestHandler<DeleteArticleCategoriesCommand>
    {
        private readonly IArticleRepository _articleRepository;

        public DeleteArticleCategoriesCommandHandler(IArticleRepository articleRepository)
        {
            _articleRepository = articleRepository;
        }

        public async Task<Unit> Handle(DeleteArticleCategoriesCommand request, CancellationToken cancellationToken)
        {
            await _articleRepository.DeleteArticleCategories(request.ArticleId);
            return Unit.Value;
        }
    }
}
