
using MediatR;
using AutoMapper;
using MaWeb.Domain.Entities.Shop;
using MaWeb.Application.Exceptions;
using MaWeb.Application.Validators.Blog;
using MaWeb.Application.Validators.Shop;
using MaWeb.Application.Contracts.Persistence.Shop;
using MaWeb.Application.Features.Shop.Requests.Commands;

namespace MaWeb.Application.Features.Shop.Handlers.Commands
{
    public class EditProductCommandHandler :
       IRequestHandler<EditProductCommand, Unit>
    {
        private readonly IMapper _mapper;
        private readonly IProductRepository _productRepository;

        public EditProductCommandHandler(IMapper mapper, IProductRepository productRepository)
        {
            _mapper = mapper;
            _productRepository = productRepository;
        }

        public async Task<Unit> Handle(EditProductCommand request, CancellationToken cancellationToken)
        {
            var validator = new EditProductValidator();
            var validationResult = await validator.ValidateAsync(request.EditProductDTO);

            if (!validationResult.IsValid)
                throw new ValidationException(validationResult);

            var product = _mapper.Map<Product>(request.EditProductDTO);
            await _productRepository.Update(product);
            return Unit.Value;
        }
    }
}
