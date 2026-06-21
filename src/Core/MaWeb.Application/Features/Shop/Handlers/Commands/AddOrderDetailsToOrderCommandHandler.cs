
using MediatR;
using AutoMapper;
using MaWeb.Domain.Entities.Shop;
using MaWeb.Application.Contracts.Persistence.Shop;
using MaWeb.Application.Features.Shop.Requests.Commands;

namespace MaWeb.Application.Features.Shop.Handlers.Commands
{
    public class AddOrderDetailsToOrderCommandHandler :
        IRequestHandler<AddOrderDetailsToOrderCommand>
    {
        private readonly IMapper _mapper;
        private readonly IProductRepository _productRepository;

        public AddOrderDetailsToOrderCommandHandler(IMapper mapper, IProductRepository productRepository)
        {
            _mapper = mapper;
            _productRepository = productRepository;
        }

        public async Task<Unit> Handle(AddOrderDetailsToOrderCommand request, CancellationToken cancellationToken)
        {
            var orderDetails = _mapper.Map<List<OrderDetail>>(request.OrderDetailDTOs);
            await _productRepository.AddOrderDetailsToOrder(request.OrderId, orderDetails);
            return Unit.Value;
        }
    }
}
