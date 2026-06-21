
using MediatR;
using MaWeb.Application.Contracts.Persistence.Grouping;
using MaWeb.Application.Features.Grouping.Requests.Queries;

namespace MaWeb.Application.Features.Grouping.Handlers.Queries
{
    public class CategoryExistsByIdRequestHandler :
        IRequestHandler<CategoryExistsByIdRequest, bool>
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryExistsByIdRequestHandler(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<bool> Handle(CategoryExistsByIdRequest request, CancellationToken cancellationToken)
        {
            return await _categoryRepository.ExistsById(request.Id);
        }
    }
}
