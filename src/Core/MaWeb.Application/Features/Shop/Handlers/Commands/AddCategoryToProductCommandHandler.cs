
using MediatR;
using MaWeb.Application.Contracts.Persistence.Shop;
using MaWeb.Application.Features.Shop.Requests.Commands;

namespace MaWeb.Application.Features.Shop.Handlers.Commands
{
    public class AddCategoryToProductCommandHandler :
    IRequestHandler<AddCategoryToProductCommand>
    {
        private readonly IProductRepository _productRepository;

        public AddCategoryToProductCommandHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<Unit> Handle(AddCategoryToProductCommand request, CancellationToken cancellationToken)
        {
            await _productRepository.AddCategoryToProduct(request.ProductId, request.CategoryId);
            return Unit.Value;
        }
    }
}
