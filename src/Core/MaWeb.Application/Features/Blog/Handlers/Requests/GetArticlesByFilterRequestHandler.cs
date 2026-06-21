
using MediatR;
using AutoMapper;
using MaWeb.Application.DTOs.Blog;
using MaWeb.Application.Contracts.Persistence.Blog;
using MaWeb.Application.Features.Blog.Requests.Queries;

namespace MaWeb.Application.Features.Blog.Handlers.Requests
{
    public class GetArticlesByFilterRequestHandler :
        IRequestHandler<GetArticlesByFilterRequest, IEnumerable<ArticleDTO>>
    {
        private readonly IMapper _mapper;
        private readonly IArticleRepository _articleRepository;

        public GetArticlesByFilterRequestHandler(IMapper mapper, IArticleRepository articleRepository)
        {
            _mapper = mapper;
            _articleRepository = articleRepository;
        }

        public async Task<IEnumerable<ArticleDTO>> Handle(GetArticlesByFilterRequest request, CancellationToken cancellationToken)
        {
            var articles = await _articleRepository.GetArticlesByFilter(request.Filter, request.CategoryId, request.Page, request.Take);
            return _mapper.Map<IEnumerable<ArticleDTO>>(articles);
        }
    }
}
