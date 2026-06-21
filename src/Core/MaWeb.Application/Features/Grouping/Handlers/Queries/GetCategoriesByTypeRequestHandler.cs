
using MediatR;
using AutoMapper;
using MaWeb.Application.DTOs.Grouping;
using MaWeb.Application.Contracts.Persistence.Grouping;
using MaWeb.Application.Features.Grouping.Requests.Queries;

namespace MaWeb.Application.Features.Grouping.Handlers.Queries
{
    public class GetCategoriesByTypeRequestHandler :
        IRequestHandler<GetCategoriesByTypeRequest, IEnumerable<CategoryDTO>>
    {
        private readonly IMapper _mapper;
        private readonly ICategoryRepository _categoryRepository;

        public GetCategoriesByTypeRequestHandler(IMapper mapper, ICategoryRepository categoryRepository)
        {
            _mapper = mapper;
            _categoryRepository = categoryRepository;
        }

        public async Task<IEnumerable<CategoryDTO>> Handle(GetCategoriesByTypeRequest request, CancellationToken cancellationToken)
        {
            var categories = await _categoryRepository.GetCategoriesByType(request.CategoryType);
            return _mapper.Map<IEnumerable<CategoryDTO>>(categories);
        }
    }
}
