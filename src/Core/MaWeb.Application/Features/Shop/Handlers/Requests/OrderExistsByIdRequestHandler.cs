
using MediatR;
using MaWeb.Application.Contracts.Persistence.Shop;
using MaWeb.Application.Features.Shop.Requests.Queries;

namespace MaWeb.Application.Features.Shop.Handlers.Requests
{
    public class OrderExistsByIdRequestHandler :
         IRequestHandler<OrderExistsByIdRequest, bool>
    {
        private readonly IProductRepository _productRepository;

        public OrderExistsByIdRequestHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<bool> Handle(OrderExistsByIdRequest request, CancellationToken cancellationToken)
        {
            return await _productRepository.OrderExistsById(request.Id);
        }
    }
}
