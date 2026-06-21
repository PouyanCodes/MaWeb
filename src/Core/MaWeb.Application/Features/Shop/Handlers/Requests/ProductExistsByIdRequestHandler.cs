
using MediatR;
using MaWeb.Application.Contracts.Persistence.Shop;
using MaWeb.Application.Features.Shop.Requests.Queries;

namespace MaWeb.Application.Features.Shop.Handlers.Requests
{
    public class ProductExistsByIdRequestHandler :
       IRequestHandler<ProductExistsByIdRequest, bool>
    {
        private readonly IProductRepository _productRepository;

        public ProductExistsByIdRequestHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<bool> Handle(ProductExistsByIdRequest request, CancellationToken cancellationToken)
        {
            return await _productRepository.ExistsById(request.Id);
        }
    }
}
