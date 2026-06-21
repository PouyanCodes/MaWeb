
using MediatR;
using AutoMapper;
using MaWeb.Domain.Entities.Blog;
using MaWeb.Application.Contracts.Persistence.Blog;
using MaWeb.Application.Features.Blog.Requests.Commands;

namespace MaWeb.Application.Features.Blog.Handlers.Commands
{
    public class DeleteArticleByEntityCommandHandler :
        IRequestHandler<DeleteArticleByEntityCommand>
    {
        private readonly IMapper _mapper;
        private readonly IArticleRepository _articleRepository;

        public DeleteArticleByEntityCommandHandler(IMapper mapper, IArticleRepository articleRepository)
        {
            _mapper = mapper;
            _articleRepository = articleRepository;
        }

        public async Task<Unit> Handle(DeleteArticleByEntityCommand request, CancellationToken cancellationToken)
        {
            var article = _mapper.Map<Article>(request.ArticleDTO);
            await _articleRepository.Delete(article);
            return Unit.Value;
        }
    }
}
