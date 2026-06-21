
using MediatR;
using MaWeb.Application.Contracts.Persistence.Grouping;
using MaWeb.Application.Features.Grouping.Requests.Commands;

namespace MaWeb.Application.Features.Grouping.Handlers.Commands
{
    public class DeleteManyCategoriesCommandHandler :
       IRequestHandler<DeleteManyCategoriesCommand>
    {
        private readonly ICategoryRepository _categoryRepository;

        public DeleteManyCategoriesCommandHandler(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<Unit> Handle(DeleteManyCategoriesCommand request, CancellationToken cancellationToken)
        {
            await _categoryRepository.DeleteMany(request.EntitiesId);
            return Unit.Value;
        }
    }
}
