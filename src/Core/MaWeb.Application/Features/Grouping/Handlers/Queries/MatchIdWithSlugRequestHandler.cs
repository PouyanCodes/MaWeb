
using MediatR;
using MaWeb.Application.Contracts.Persistence.Grouping;
using MaWeb.Application.Features.Grouping.Requests.Queries;

namespace MaWeb.Application.Features.Grouping.Handlers.Queries
{
    public class MatchIdWithSlugRequestHandler :
        IRequestHandler<MatchIdWithSlugRequest, bool>

    {
        private readonly ICategoryRepository _categoryRepository;

        public MatchIdWithSlugRequestHandler(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<bool> Handle(MatchIdWithSlugRequest request, CancellationToken cancellationToken)
        {
            return await _categoryRepository.MatchIdWithSlug(request.Id, request.Slug);
        }
    }
}
