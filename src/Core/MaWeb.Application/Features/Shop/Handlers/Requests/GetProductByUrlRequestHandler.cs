
using MediatR;
using AutoMapper;
using MaWeb.Application.DTOs.Shop;
using MaWeb.Application.Contracts.Persistence.Shop;
using MaWeb.Application.Features.Shop.Requests.Queries;

namespace MaWeb.Application.Features.Shop.Handlers.Requests
{
    public class GetProductByUrlRequestHandler :
      IRequestHandler<GetProductByUrlRequest, ProductDTO>
    {
        private readonly IMapper _mapper;
        private readonly IProductRepository _productRepository;

        public GetProductByUrlRequestHandler(IMapper mapper, IProductRepository productRepository)
        {
            _mapper = mapper;
            _productRepository = productRepository;
        }

        public async Task<ProductDTO> Handle(GetProductByUrlRequest request, CancellationToken cancellationToken)
        {
            var product = await _productRepository.GetByUrl(request.Url);
            return _mapper.Map<ProductDTO>(product);
        }
    }
}
