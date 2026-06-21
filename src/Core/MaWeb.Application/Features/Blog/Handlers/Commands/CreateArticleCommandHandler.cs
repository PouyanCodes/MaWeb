
using MediatR;
using AutoMapper;
using MaWeb.Domain.Entities.Blog;
using MaWeb.Application.Exceptions;
using MaWeb.Application.Validators.Blog;
using MaWeb.Application.Contracts.Persistence.Blog;
using MaWeb.Application.Features.Blog.Requests.Commands;

namespace MaWeb.Application.Features.Blog.Handlers.Commands
{
    public class CreateArticleCommandHandler :
        IRequestHandler<CreateArticleCommand, int>
    {
        private readonly IMapper _mapper;
        private readonly IArticleRepository _articleRepository;

        public CreateArticleCommandHandler(IMapper mapper, IArticleRepository articleRepository)
        {
            _mapper = mapper;
            _articleRepository = articleRepository;
        }

        public async Task<int> Handle(CreateArticleCommand request, CancellationToken cancellationToken)
        {
            var validator = new CreateArticleValidator();
            var validationResult = await validator.ValidateAsync(request.CreateArticleDTO);

            if (!validationResult.IsValid)
                throw new ValidationException(validationResult);

            var article = _mapper.Map<Article>(request.CreateArticleDTO);
            return await _articleRepository.Add(article);
        }
    }
}
