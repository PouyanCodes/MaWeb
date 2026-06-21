
using MediatR;
using MaWeb.Application.Contracts.Persistence.Shop;
using MaWeb.Application.Features.Shop.Requests.Commands;

namespace MaWeb.Application.Features.Shop.Handlers.Commands
{
    public class AddCategoriesToProductCommandHandler :
    IRequestHandler<AddCategoriesToProductCommand>
    {
        private readonly IProductRepository _productRepository;

        public AddCategoriesToProductCommandHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<Unit> Handle(AddCategoriesToProductCommand request, CancellationToken cancellationToken)
        {
            await _productRepository.AddCategoriesToProduct(request.ProductId, request.CategoryIds);
            return Unit.Value;
        }
    }
}
