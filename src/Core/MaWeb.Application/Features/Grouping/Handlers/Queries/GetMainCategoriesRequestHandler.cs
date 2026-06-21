
using MediatR;
using AutoMapper;
using MaWeb.Application.DTOs.Grouping;
using MaWeb.Application.Contracts.Persistence.Grouping;
using MaWeb.Application.Features.Grouping.Requests.Queries;

namespace MaWeb.Application.Features.Grouping.Handlers.Queries
{
    public class GetMainCategoriesRequestHandler :
        IRequestHandler<GetMainCategoriesRequest, IEnumerable<CategoryDTO>>
    {
        private readonly IMapper _mapper;
        private readonly ICategoryRepository _categoryRepository;

        public GetMainCategoriesRequestHandler(IMapper mapper, ICategoryRepository categoryRepository)
        {
            _mapper = mapper;
            _categoryRepository = categoryRepository;
        }

        public async Task<IEnumerable<CategoryDTO>> Handle(GetMainCategoriesRequest request, CancellationToken cancellationToken)
        {
            var categories = await _categoryRepository.GetMainCategories();
            return _mapper.Map<IEnumerable<CategoryDTO>>(categories);
        }
    }
}
