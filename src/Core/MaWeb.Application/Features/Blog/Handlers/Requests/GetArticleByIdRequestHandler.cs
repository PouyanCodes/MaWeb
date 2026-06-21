
using MediatR;
using AutoMapper;
using MaWeb.Application.DTOs.Blog;
using MaWeb.Application.Contracts.Persistence.Blog;
using MaWeb.Application.Features.Blog.Requests.Queries;

namespace MaWeb.Application.Features.Blog.Handlers.Requests
{
    public class GetArticleByIdRequestHandler :
        IRequestHandler<GetArticleByIdRequest, ArticleDTO>
    {
        private readonly IMapper _mapper;
        private readonly IArticleRepository _articleRepository;

        public GetArticleByIdRequestHandler(IMapper mapper, IArticleRepository articleRepository)
        {
            _mapper = mapper;
            _articleRepository = articleRepository;
        }

        public async Task<ArticleDTO> Handle(GetArticleByIdRequest request, CancellationToken cancellationToken)
        {
            var article = await _articleRepository.GetById(request.Id);
            return _mapper.Map<ArticleDTO>(article);
        }
    }
}
