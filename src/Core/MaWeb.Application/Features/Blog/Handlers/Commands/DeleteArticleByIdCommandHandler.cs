
using MediatR;
using MaWeb.Application.Contracts.Persistence.Blog;
using MaWeb.Application.Features.Blog.Requests.Commands;

namespace MaWeb.Application.Features.Blog.Handlers.Commands
{
    public class DeleteArticleByIdCommandHandler :
        IRequestHandler<DeleteArticleByIdCommand>
    {
        private readonly IArticleRepository _articleRepository;

        public DeleteArticleByIdCommandHandler(IArticleRepository articleRepository)
        {
            _articleRepository = articleRepository;
        }

        public async Task<Unit> Handle(DeleteArticleByIdCommand request, CancellationToken cancellationToken)
        {
            await _articleRepository.Delete(request.Id);
            return Unit.Value;
        }
    }
}
