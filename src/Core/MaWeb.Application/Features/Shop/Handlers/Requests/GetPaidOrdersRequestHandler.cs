
using MediatR;
using AutoMapper;
using MaWeb.Application.DTOs.Shop;
using MaWeb.Application.Contracts.Persistence.Shop;
using MaWeb.Application.Features.Shop.Requests.Queries;

namespace MaWeb.Application.Features.Shop.Handlers.Requests
{
    public class GetPaidOrdersRequestHandler :
         IRequestHandler<GetPaidOrdersRequest, IEnumerable<OrderDTO>>
    {
        private readonly IMapper _mapper;
        private readonly IProductRepository _productRepository;

        public GetPaidOrdersRequestHandler(IMapper mapper, IProductRepository productRepository)
        {
            _mapper = mapper;
            _productRepository = productRepository;
        }

        public async Task<IEnumerable<OrderDTO>> Handle(GetPaidOrdersRequest request,CancellationToken cancellationToken)
        {
            var paidOrders = await _productRepository.GetPaidOrders();
            return _mapper.Map<IEnumerable<OrderDTO>>(paidOrders);
        }
    }
}
