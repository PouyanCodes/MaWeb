
using MediatR;
using AutoMapper;
using MaWeb.Application.DTOs.Shop;
using MaWeb.Application.Contracts.Persistence.Shop;
using MaWeb.Application.Features.Shop.Requests.Queries;

namespace MaWeb.Application.Features.Shop.Handlers.Requests
{
    public class GetProductsByCategorySlugRequestHandler :
      IRequestHandler<GetProductsByCategorySlugRequest, IEnumerable<ProductDTO>>
    {
        private readonly IMapper _mapper;
        private readonly IProductRepository _productRepository;

        public GetProductsByCategorySlugRequestHandler(IMapper mapper, IProductRepository productRepository)
        {
            _mapper = mapper;
            _productRepository = productRepository;
        }

        public async Task<IEnumerable<ProductDTO>> Handle(GetProductsByCategorySlugRequest request, CancellationToken cancellationToken)
        {
            var products = await _productRepository.GetByCategory(request.Slug);
            return _mapper.Map<IEnumerable<ProductDTO>>(products);
        }
    }
}
