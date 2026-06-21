
using MediatR;
using AutoMapper;
using MaWeb.Application.DTOs.Blog;
using MaWeb.Application.Contracts.Persistence.Blog;
using MaWeb.Application.Features.Blog.Requests.Queries;

namespace MaWeb.Application.Features.Blog.Handlers.Requests
{
    public class GetArticleByUrlRequestHandler :
        IRequestHandler<GetArticleByUrlRequest, ArticleDTO>
    {
        private readonly IMapper _mapper;
        private readonly IArticleRepository _articleRepository;

        public GetArticleByUrlRequestHandler(IMapper mapper, IArticleRepository articleRepository)
        {
            _mapper = mapper;
            _articleRepository = articleRepository;
        }

        public async Task<ArticleDTO> Handle(GetArticleByUrlRequest request, CancellationToken cancellationToken)
        {
            var article = await _articleRepository.GetByUrl(request.Url);
            return _mapper.Map<ArticleDTO>(article);
        }
    }
}
