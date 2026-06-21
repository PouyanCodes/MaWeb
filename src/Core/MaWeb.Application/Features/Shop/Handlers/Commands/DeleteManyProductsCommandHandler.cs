
using MediatR;
using MaWeb.Application.Contracts.Persistence.Shop;
using MaWeb.Application.Features.Shop.Requests.Commands;

namespace MaWeb.Application.Features.Shop.Handlers.Commands
{
    public class DeleteManyProductsCommandHandler :
      IRequestHandler<DeleteManyProductsCommand>
    {
        private readonly IProductRepository _productRepository;

        public DeleteManyProductsCommandHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<Unit> Handle(DeleteManyProductsCommand request, CancellationToken cancellationToken)
        {
            await _productRepository.DeleteMany(request.ProductsId);
            return Unit.Value;
        }
    }
}
