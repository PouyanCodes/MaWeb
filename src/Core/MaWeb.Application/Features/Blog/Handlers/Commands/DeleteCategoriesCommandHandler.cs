
using MediatR;
using MaWeb.Application.Contracts.Persistence.Blog;
using MaWeb.Application.Features.Blog.Requests.Commands;

namespace MaWeb.Application.Features.Blog.Handlers.Commands
{
    public class DeleteCategoriesCommandHandler :
     IRequestHandler<DeleteCategoriesCommand>
    {
        private readonly IArticleRepository _articleRepository;

        public DeleteCategoriesCommandHandler(IArticleRepository articleRepository)
        {
            _articleRepository = articleRepository;
        }

        public async Task<Unit> Handle(DeleteCategoriesCommand request, CancellationToken cancellationToken)
        {
            await _articleRepository.DeleteCategories(request.CategoryId);
            return Unit.Value;
        }
    }
}
