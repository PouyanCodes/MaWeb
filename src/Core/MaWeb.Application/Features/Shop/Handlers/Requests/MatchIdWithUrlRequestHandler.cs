
using MediatR;
using MaWeb.Application.Contracts.Persistence.Shop;
using MaWeb.Application.Features.Shop.Requests.Queries;

namespace MaWeb.Application.Features.Shop.Handlers.Requests
{
    public class MatchIdWithUrlRequestHandler :
      IRequestHandler<MatchIdWithUrlRequest, bool>
    {
        private readonly IProductRepository _productRepository;

        public MatchIdWithUrlRequestHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<bool> Handle(MatchIdWithUrlRequest request, CancellationToken cancellationToken)
        {
            return await _productRepository.MatchIdWithUrl(request.Id, request.Url);
        }
    }
}
