
using MediatR;
using AutoMapper;
using MaWeb.Domain.Entities.Shop;
using MaWeb.Application.Contracts.Persistence.Shop;
using MaWeb.Application.Features.Shop.Requests.Commands;

namespace MaWeb.Application.Features.Shop.Handlers.Commands
{
    public class DeleteProductPermanentByEntityCommandHandler :
      IRequestHandler<DeleteProductPermanentByEntityCommand>
    {
        private readonly IMapper _mapper;
        private readonly IProductRepository _productRepository;

        public DeleteProductPermanentByEntityCommandHandler(IMapper mapper, IProductRepository productRepository)
        {
            _mapper = mapper;
            _productRepository = productRepository;
        }

        public async Task<Unit> Handle(DeleteProductPermanentByEntityCommand request, CancellationToken cancellationToken)
        {
            var product = _mapper.Map<Product>(request);
            await _productRepository.DeletePermanent(product);
            return Unit.Value;
        }
    }
}
