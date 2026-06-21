
using MediatR;
using MaWeb.Application.Contracts.Persistence.Grouping;
using MaWeb.Application.Features.Grouping.Requests.Commands;

namespace MaWeb.Application.Features.Grouping.Handlers.Commands
{
    public class DeleteCategoryByIdCommandHandler :
        IRequestHandler<DeleteCategoryByIdCommand>
    {
        private readonly ICategoryRepository _categoryRepository;

        public DeleteCategoryByIdCommandHandler(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<Unit> Handle(DeleteCategoryByIdCommand request, CancellationToken cancellationToken)
        {
            await _categoryRepository.Delete(request.Id);
            return Unit.Value;
        }
    }
}
