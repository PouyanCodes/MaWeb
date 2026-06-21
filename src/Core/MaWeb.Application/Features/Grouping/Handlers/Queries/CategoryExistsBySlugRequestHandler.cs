
using MediatR;
using MaWeb.Application.Contracts.Persistence.Grouping;
using MaWeb.Application.Features.Grouping.Requests.Queries;

namespace MaWeb.Application.Features.Grouping.Handlers.Queries
{
    public class CategoryExistsBySlugRequestHandler :
        IRequestHandler<CategoryExistsBySlugRequest, bool>
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryExistsBySlugRequestHandler(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<bool> Handle(CategoryExistsBySlugRequest request, CancellationToken cancellationToken)
        {
            return await _categoryRepository.ExistsBySlug(request.Slug);
        }
    }
}
