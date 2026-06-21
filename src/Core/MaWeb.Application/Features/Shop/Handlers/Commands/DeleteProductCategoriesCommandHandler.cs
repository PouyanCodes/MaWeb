
using MediatR;
using MaWeb.Application.Contracts.Persistence.Shop;
using MaWeb.Application.Features.Shop.Requests.Commands;

namespace MaWeb.Application.Features.Shop.Handlers.Commands
{
    public class DeleteProductCategoriesCommandHandler :
       IRequestHandler<DeleteProductCategoriesCommand>
    {
        private readonly IProductRepository _productRepository;

        public DeleteProductCategoriesCommandHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<Unit> Handle(DeleteProductCategoriesCommand request, CancellationToken cancellationToken)
        {
            await _productRepository.DeleteProductCategories(request.ProductId);
            return Unit.Value;
        }
    }
}
