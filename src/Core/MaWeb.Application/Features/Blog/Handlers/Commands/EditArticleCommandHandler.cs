
using MediatR;
using AutoMapper;
using MaWeb.Domain.Entities.Blog;
using MaWeb.Application.Exceptions;
using MaWeb.Application.Validators.Blog;
using MaWeb.Application.Contracts.Persistence.Blog;
using MaWeb.Application.Features.Blog.Requests.Commands;

namespace MaWeb.Application.Features.Blog.Handlers.Commands
{
    public class EditArticleCommandHandler :
      IRequestHandler<EditArticleCommand, Unit>
    {
        private readonly IMapper _mapper;
        private readonly IArticleRepository _articleRepository;

        public EditArticleCommandHandler(IMapper mapper, IArticleRepository articleRepository)
        {
            _mapper = mapper;
            _articleRepository = articleRepository;
        }

        public async Task<Unit> Handle(EditArticleCommand request, CancellationToken cancellationToken)
        {
            var validator = new EditArticleValidator();
            var validationResult = await validator.ValidateAsync(request.EditArticleDTO);

            if (!validationResult.IsValid)
                throw new ValidationException(validationResult);

            var article = _mapper.Map<Article>(request.EditArticleDTO);
            await _articleRepository.Update(article);
            return Unit.Value;
        }
    }
}
