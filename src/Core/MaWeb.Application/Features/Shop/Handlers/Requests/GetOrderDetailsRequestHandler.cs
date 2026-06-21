
using MediatR;
using AutoMapper;
using MaWeb.Application.DTOs.Shop;
using MaWeb.Application.Contracts.Persistence.Shop;
using MaWeb.Application.Features.Shop.Requests.Queries;

namespace MaWeb.Application.Features.Shop.Handlers.Requests
{
    public class GetOrderDetailsRequestHandler :
        IRequestHandler<GetOrderDetailsRequest, IEnumerable<OrderDetailDTO>>
    {
        private readonly IMapper _mapper;
        private readonly IProductRepository _productRepository;

        public GetOrderDetailsRequestHandler(IMapper mapper, IProductRepository productRepository)
        {
            _mapper = mapper;
            _productRepository = productRepository;
        }

        public async Task<IEnumerable<OrderDetailDTO>> Handle(GetOrderDetailsRequest request, CancellationToken cancellationToken)
        {
            var orderDetails = await _productRepository.GetOrderDetails(request.orderId);
            return _mapper.Map<IEnumerable<OrderDetailDTO>>(orderDetails);
        }
    }
}
