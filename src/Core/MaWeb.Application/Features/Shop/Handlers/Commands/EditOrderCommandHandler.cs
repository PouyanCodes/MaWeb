
using MediatR;
using AutoMapper;
using MaWeb.Domain.Entities.Shop;
using MaWeb.Application.Exceptions;
using MaWeb.Application.Validators.Shop;
using MaWeb.Application.Contracts.Persistence.Shop;
using MaWeb.Application.Features.Shop.Requests.Commands;

namespace MaWeb.Application.Features.Shop.Handlers.Commands
{
    public class EditOrderCommandHandler :
        IRequestHandler<EditOrderCommand, Unit>
    {
        private readonly IMapper _mapper;
        private readonly IProductRepository _productRepository;

        public EditOrderCommandHandler(IMapper mapper, IProductRepository productRepository)
        {
            _mapper = mapper;
            _productRepository = productRepository;
        }

        public async Task<Unit> Handle(EditOrderCommand request, CancellationToken cancellationToken)
        {
            var validator = new EditOrderValidator();
            var validationResult = await validator.ValidateAsync(request.EditOrderDTO);

            if (!validationResult.IsValid)
                throw new ValidationException(validationResult);

            var order = _mapper.Map<Order>(request.EditOrderDTO);
            await _productRepository.EditOrder(order);
            return Unit.Value;
        }
    }
}
