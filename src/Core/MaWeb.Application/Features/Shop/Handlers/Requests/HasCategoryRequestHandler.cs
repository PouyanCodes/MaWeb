
using MediatR;
using MaWeb.Application.Contracts.Persistence.Shop;
using MaWeb.Application.Features.Shop.Requests.Queries;

namespace MaWeb.Application.Features.Shop.Handlers.Requests
{
    public class HasCategoryRequestHandler :
     IRequestHandler<HasCategoryRequest, bool>
    {
        private readonly IProductRepository _productRepository;

        public HasCategoryRequestHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public Task<bool> Handle(HasCategoryRequest request, CancellationToken cancellationToken)
        {
            return _productRepository.HasCategory(request.ProductId);
        }
    }
}
