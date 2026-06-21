
using MediatR;
using MaWeb.Application.Contracts.Persistence.Shop;
using MaWeb.Application.Features.Shop.Requests.Commands;

namespace MaWeb.Application.Features.Shop.Handlers.Commands
{
    public class DeleteOrderByIdCommandHandler :
        IRequestHandler<DeleteOrderByIdCommand>
    {
        private readonly IProductRepository _productRepository;

        public DeleteOrderByIdCommandHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<Unit> Handle(DeleteOrderByIdCommand request, CancellationToken cancellationToken)
        {
            await _productRepository.DeleteOrder(request.Id);
            return Unit.Value;
        }
    }
}
