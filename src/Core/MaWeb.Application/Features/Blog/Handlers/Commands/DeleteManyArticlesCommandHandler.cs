
using MediatR;
using MaWeb.Application.Contracts.Persistence.Blog;
using MaWeb.Application.Features.Blog.Requests.Commands;

namespace MaWeb.Application.Features.Blog.Handlers.Commands
{
    public class DeleteManyArticlesCommandHandler :
       IRequestHandler<DeleteManyArticlesCommand>
    {
        private readonly IArticleRepository _articleRepository;

        public DeleteManyArticlesCommandHandler(IArticleRepository articleRepository)
        {
            _articleRepository = articleRepository;
        }

        public async Task<Unit> Handle(DeleteManyArticlesCommand request, CancellationToken cancellationToken)
        {
            await _articleRepository.DeleteMany(request.ArticlesId);
            return Unit.Value;
        }
    }
}
