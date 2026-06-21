
using MediatR;
using AutoMapper;
using MaWeb.Application.DTOs.Grouping;
using MaWeb.Application.Contracts.Persistence.Grouping;
using MaWeb.Application.Features.Grouping.Requests.Queries;

namespace MaWeb.Application.Features.Grouping.Handlers.Queries
{
    public class GetCategoriesRequestHandler :
        IRequestHandler<GetCategoriesRequest, IEnumerable<CategoryDTO>>
    {
        private readonly IMapper _mapper;
        private readonly ICategoryRepository _categoryRepository;

        public GetCategoriesRequestHandler(IMapper mapper, ICategoryRepository categoryRepository)
        {
            _mapper = mapper;
            _categoryRepository = categoryRepository;
        }

        public async Task<IEnumerable<CategoryDTO>> Handle(GetCategoriesRequest request, CancellationToken cancellationToken)
        {
            var categories = await _categoryRepository.GetAll();
            return _mapper.Map<IEnumerable<CategoryDTO>>(categories);
        }
    }
}
