
using MediatR;
using MaWeb.Application.Contracts.Persistence.Blog;
using MaWeb.Application.Features.Blog.Requests.Commands;

namespace MaWeb.Application.Features.Blog.Handlers.Commands
{
    public class AddCategoriesToArticleCommandHandler :
       IRequestHandler<AddCategoriesToArticleCommand>
    {
        private readonly IArticleRepository _articleRepository;

        public AddCategoriesToArticleCommandHandler(IArticleRepository articleRepository)
        {
            _articleRepository = articleRepository;
        }

        public async Task<Unit> Handle(AddCategoriesToArticleCommand request, CancellationToken cancellationToken)
        {
            await _articleRepository.AddCategoriesToArticle(request.ArticleId, request.CategoryIds);
            return Unit.Value;
        }
    }
}
