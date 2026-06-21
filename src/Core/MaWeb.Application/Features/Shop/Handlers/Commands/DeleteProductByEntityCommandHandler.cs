
using MediatR;
using AutoMapper;
using MaWeb.Domain.Entities.Shop;
using MaWeb.Application.Contracts.Persistence.Shop;
using MaWeb.Application.Features.Shop.Requests.Commands;

namespace MaWeb.Application.Features.Shop.Handlers.Commands
{
    public class DeleteProductByEntityCommandHandler :
       IRequestHandler<DeleteProductByEntityCommand>
    {
        private readonly IMapper _mapper;
        private readonly IProductRepository _productRepository;

        public DeleteProductByEntityCommandHandler(IMapper mapper, IProductRepository productRepository)
        {
            _mapper = mapper;
            _productRepository = productRepository;
        }

        public async Task<Unit> Handle(DeleteProductByEntityCommand request, CancellationToken cancellationToken)
        {
            var product = _mapper.Map<Product>(request.ProductDTO);
            await _productRepository.Delete(product);
            return Unit.Value;
        }
    }
}
