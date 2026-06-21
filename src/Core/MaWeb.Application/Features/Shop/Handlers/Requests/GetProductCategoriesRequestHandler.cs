
using MediatR;
using MaWeb.Application.Contracts.Persistence.Shop;
using MaWeb.Application.Features.Shop.Requests.Queries;

namespace MaWeb.Application.Features.Shop.Handlers.Requests
{
    public class GetProductCategoriesRequestHandler :
      IRequestHandler<GetProductCategoriesRequest, IEnumerable<int>>
    {
        private readonly IProductRepository _productRepository;

        public GetProductCategoriesRequestHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<IEnumerable<int>> Handle(GetProductCategoriesRequest request, CancellationToken cancellationToken)
        {
            return await _productRepository.GetProductCategories(request.ProductId);
        }
    }
}
