
using MediatR;
using MaWeb.Application.Contracts.Persistence.Shop;
using MaWeb.Application.Features.Shop.Requests.Queries;

namespace MaWeb.Application.Features.Shop.Handlers.Requests
{
    public class ProductExistsByUrlRequestHandler :
      IRequestHandler<ProductExistsByUrlRequest, bool>
    {
        private readonly IProductRepository _productRepository;

        public ProductExistsByUrlRequestHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<bool> Handle(ProductExistsByUrlRequest request, CancellationToken cancellationToken)
        {
            return await _productRepository.ExistsByUrl(request.Url);
        }
    }
}
