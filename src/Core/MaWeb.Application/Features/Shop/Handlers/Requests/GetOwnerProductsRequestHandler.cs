
using MediatR;
using AutoMapper;
using MaWeb.Application.DTOs.Shop;
using MaWeb.Application.Contracts.Persistence.Shop;
using MaWeb.Application.Features.Shop.Requests.Queries;

namespace MaWeb.Application.Features.Shop.Handlers.Requests
{
    public class GetOwnerProductsRequestHandler :
      IRequestHandler<GetOwnerProductsRequest, IEnumerable<ProductDTO>>
    {
        private readonly IMapper _mapper;
        private readonly IProductRepository _productRepository;

        public GetOwnerProductsRequestHandler(IMapper mapper, IProductRepository productRepository)
        {
            _mapper = mapper;
            _productRepository = productRepository;
        }

        public async Task<IEnumerable<ProductDTO>> Handle(GetOwnerProductsRequest request, CancellationToken cancellationToken)
        {
            var products = await _productRepository.GetOwnerContents(request.OwnerId, request.Count);
            return _mapper.Map<IEnumerable<ProductDTO>>(products);
        }
    }
}
