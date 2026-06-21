
using MediatR;
using MaWeb.Application.Contracts.Persistence.Shop;
using MaWeb.Application.Features.Shop.Requests.Commands;

namespace MaWeb.Application.Features.Shop.Handlers.Commands
{
    public class DeleteOrderDetailByIdCommandHandler :
        IRequestHandler<DeleteOrderDetailByIdCommand>
    {
        private readonly IProductRepository _productRepository;

        public DeleteOrderDetailByIdCommandHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<Unit> Handle(DeleteOrderDetailByIdCommand request, CancellationToken cancellationToken)
        {
            await _productRepository.DeleteOrderDetail(request.Id);
            return Unit.Value;
        }
    }
}
