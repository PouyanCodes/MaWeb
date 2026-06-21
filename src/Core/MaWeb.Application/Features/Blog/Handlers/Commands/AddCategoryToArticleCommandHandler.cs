
using MediatR;
using MaWeb.Application.Contracts.Persistence.Blog;
using MaWeb.Application.Features.Blog.Requests.Commands;

namespace MaWeb.Application.Features.Blog.Handlers.Commands
{
    public class AddCategoryToArticleCommandHandler :
        IRequestHandler<AddCategoryToArticleCommand>
    {
        private readonly IArticleRepository _articleRepository;

        public AddCategoryToArticleCommandHandler(IArticleRepository articleRepository)
        {
            _articleRepository = articleRepository;
        }

        public async Task<Unit> Handle(AddCategoryToArticleCommand request, CancellationToken cancellationToken)
        {
            await _articleRepository.AddCategoryToArticle(request.ArticleId, request.CategoryId);
            return Unit.Value;
        }
    }
}
