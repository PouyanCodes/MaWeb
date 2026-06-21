
using MediatR;
using MaWeb.Application.Contracts.Persistence.Shop;
using MaWeb.Application.Features.Shop.Requests.Commands;

namespace MaWeb.Application.Features.Shop.Handlers.Commands
{
    public class DeleteProductPermanentByIdCommandHandler :
     IRequestHandler<DeleteProductPermanentByIdCommand>
    {
        private readonly IProductRepository _productRepository;

        public DeleteProductPermanentByIdCommandHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<Unit> Handle(DeleteProductPermanentByIdCommand request, CancellationToken cancellationToken)
        {
            await _productRepository.DeletePermanent(request.Id);
            return Unit.Value;
        }
    }
}
