
using MediatR;
using AutoMapper;
using MaWeb.Application.DTOs.Shop;
using MaWeb.Application.Contracts.Persistence.Shop;
using MaWeb.Application.Features.Shop.Requests.Queries;

namespace MaWeb.Application.Features.Shop.Handlers.Requests
{
    public class GetOrderByIdRequestHandler :
         IRequestHandler<GetOrderByIdRequest, OrderDTO>
    {
        private readonly IMapper _mapper;
        private readonly IProductRepository _productRepository;

        public GetOrderByIdRequestHandler(IMapper mapper, IProductRepository productRepository)
        {
            _mapper = mapper;
            _productRepository = productRepository;
        }

        public async Task<OrderDTO> Handle(GetOrderByIdRequest request, CancellationToken cancellationToken)
        {
            var order = await _productRepository.GetOrderById(request.Id);
            return _mapper.Map<OrderDTO>(order);
        }
    }
}
