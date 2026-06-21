
using MediatR;
using AutoMapper;
using MaWeb.Application.DTOs.Blog;
using MaWeb.Application.Contracts.Persistence.Blog;
using MaWeb.Application.Features.Blog.Requests.Queries;

namespace MaWeb.Application.Features.Blog.Handlers.Requests
{
    public class GetOwnerArticlesRequestHandler :
        IRequestHandler<GetOwnerArticlesRequest, IEnumerable<ArticleDTO>>
    {
        private readonly IMapper _mapper;
        private readonly IArticleRepository _articleRepository;

        public GetOwnerArticlesRequestHandler(IMapper mapper, IArticleRepository articleRepository)
        {
            _mapper = mapper;
            _articleRepository = articleRepository;
        }

        public async Task<IEnumerable<ArticleDTO>> Handle(GetOwnerArticlesRequest request, CancellationToken cancellationToken)
        {
            var articles = await _articleRepository.GetOwnerContents(request.OwnerId, request.Count);
            return _mapper.Map<IEnumerable<ArticleDTO>>(articles);
        }
    }
}
