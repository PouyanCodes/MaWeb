
using MediatR;
using MaWeb.Application.Contracts.Persistence.Shop;
using MaWeb.Application.Features.Shop.Requests.Commands;

namespace MaWeb.Application.Features.Shop.Handlers.Commands
{
    public class DeleteCategoriesCommandHandler :
     IRequestHandler<DeleteCategoriesCommand>
    {
        private readonly IProductRepository _productRepository;

        public DeleteCategoriesCommandHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<Unit> Handle(DeleteCategoriesCommand request, CancellationToken cancellationToken)
        {
            await _productRepository.DeleteCategories(request.CategoryId);
            return Unit.Value;
        }
    }
}
