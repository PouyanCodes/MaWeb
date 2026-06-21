
using MediatR;
using MaWeb.Application.Contracts.Persistence.Grouping;
using MaWeb.Application.Features.Grouping.Requests.Commands;

namespace MaWeb.Application.Features.Grouping.Handlers.Commands
{
    public class DeleteCategoryPermanentByIdCommandHandler :
        IRequestHandler<DeleteCategoryPermanentByIdCommand>
    {
        private readonly ICategoryRepository _categoryRepository;

        public DeleteCategoryPermanentByIdCommandHandler(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<Unit> Handle(DeleteCategoryPermanentByIdCommand request, CancellationToken cancellationToken)
        {
            await _categoryRepository.Delete(request.Id);
            return Unit.Value;
        }
    }
}