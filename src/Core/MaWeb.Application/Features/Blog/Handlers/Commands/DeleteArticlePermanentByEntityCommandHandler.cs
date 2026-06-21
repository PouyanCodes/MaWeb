
using MediatR;
using AutoMapper;
using MaWeb.Domain.Entities.Blog;
using MaWeb.Application.Contracts.Persistence.Blog;
using MaWeb.Application.Features.Blog.Requests.Commands;

namespace MaWeb.Application.Features.Blog.Handlers.Commands
{
    public class DeleteArticlePermanentByEntityCommandHandler :
       IRequestHandler<DeleteArticlePermanentByEntityCommand>
    {
        private readonly IMapper _mapper;
        private readonly IArticleRepository _articleRepository;

        public DeleteArticlePermanentByEntityCommandHandler(IMapper mapper, IArticleRepository articleRepository)
        {
            _mapper = mapper;
            _articleRepository = articleRepository;
        }

        public async Task<Unit> Handle(DeleteArticlePermanentByEntityCommand request, CancellationToken cancellationToken)
        {
            var article = _mapper.Map<Article>(request);
            await _articleRepository.DeletePermanent(article);
            return Unit.Value;
        }
    }
}
