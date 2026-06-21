
using MediatR;
using AutoMapper;
using MaWeb.Application.DTOs.Grouping;
using MaWeb.Application.Contracts.Persistence.Grouping;
using MaWeb.Application.Features.Grouping.Requests.Queries;

namespace MaWeb.Application.Features.Grouping.Handlers.Queries
{
    public class GetCategoryByIdRequestHandler :
        IRequestHandler<GetCategoryByIdRequest, CategoryDTO>
    {
        private readonly IMapper _mapper;
        private readonly ICategoryRepository _categoryRepository;

        public GetCategoryByIdRequestHandler(IMapper mapper, ICategoryRepository categoryRepository)
        {
            _mapper = mapper;
            _categoryRepository = categoryRepository;
        }

        public async Task<CategoryDTO> Handle(GetCategoryByIdRequest request, CancellationToken cancellationToken)
        {
            var category = await _categoryRepository.GetById(request.Id);
            return _mapper.Map<CategoryDTO>(category);
        }
    }
}
