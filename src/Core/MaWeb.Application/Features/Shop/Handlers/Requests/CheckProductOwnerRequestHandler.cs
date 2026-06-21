
using MediatR;
using MaWeb.Application.Contracts.Persistence.Shop;
using MaWeb.Application.Features.Shop.Requests.Queries;

namespace MaWeb.Application.Features.Shop.Handlers.Requests
{
    public class CheckProductOwnerRequestHandler :
       IRequestHandler<CheckProductOwnerRequest, bool>
    {
        private readonly IProductRepository _productRepository;

        public CheckProductOwnerRequestHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<bool> Handle(CheckProductOwnerRequest request, CancellationToken cancellationToken)
        {
            return await _productRepository.CheckContentOwner(request.ProductId, request.OwnerId);
        }
    }
}
