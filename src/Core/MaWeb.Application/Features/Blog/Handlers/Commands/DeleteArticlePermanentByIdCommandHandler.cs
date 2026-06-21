
using MediatR;
using MaWeb.Application.Contracts.Persistence.Blog;
using MaWeb.Application.Features.Blog.Requests.Commands;

namespace MaWeb.Application.Features.Blog.Handlers.Commands
{
    public class DeleteArticlePermanentByIdCommandHandler :
     IRequestHandler<DeleteArticlePermanentByIdCommand>
    {
        private readonly IArticleRepository _articleRepository;

        public DeleteArticlePermanentByIdCommandHandler(IArticleRepository articleRepository)
        {
            _articleRepository = articleRepository;
        }

        public async Task<Unit> Handle(DeleteArticlePermanentByIdCommand request, CancellationToken cancellationToken)
        {
            await _articleRepository.DeletePermanent(request.Id);
            return Unit.Value;
        }
    }
}
