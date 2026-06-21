
using MediatR;
using AutoMapper;
using MaWeb.Domain.Entities.Shop;
using MaWeb.Application.Exceptions;
using MaWeb.Application.Validators.Shop;
using MaWeb.Application.Contracts.Persistence.Shop;
using MaWeb.Application.Features.Shop.Requests.Commands;

namespace MaWeb.Application.Features.Shop.Handlers.Commands
{
    public class CreateOrderCommandHandler :
        IRequestHandler<CreateOrderCommand, int>
    {
        private readonly IMapper _mapper;
        private readonly IProductRepository _productRepository;

        public CreateOrderCommandHandler(IMapper mapper, IProductRepository productRepository)
        {
            _mapper = mapper;
            _productRepository = productRepository;
        }

        public async Task<int> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
        {
            var validator = new CreateOrderValidator();
            var validationResult = await validator.ValidateAsync(request.CreateOrdertDTO);

            if (!validationResult.IsValid)
                throw new ValidationException(validationResult);

            var order = _mapper.Map<Order>(request.CreateOrdertDTO);
            return await _productRepository.CreateOrder(order);
        }
    }
}
