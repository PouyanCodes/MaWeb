
using MediatR;
using AutoMapper;
using MaWeb.Application.Exceptions;
using MaWeb.Domain.Entities.Grouping;
using MaWeb.Application.Validators.Grouping;
using MaWeb.Application.Contracts.Persistence.Grouping;
using MaWeb.Application.Features.Grouping.Requests.Commands;

namespace MaWeb.Application.Features.Grouping.Handlers.Commands
{
    public class EditCategoryCommandHandler :
        IRequestHandler<EditCategoryCommand, Unit>
    {
        private readonly IMapper _mapper;
        private readonly ICategoryRepository _categoryRepository;

        public EditCategoryCommandHandler(IMapper mapper, ICategoryRepository categoryRepository)
        {
            _mapper = mapper;
            _categoryRepository = categoryRepository;
        }

        public async Task<Unit> Handle(EditCategoryCommand request, CancellationToken cancellationToken)
        {
            var validator = new EditCategoryValidator();
            var validationResult = await validator.ValidateAsync(request.EditCategoryDTO);

            if (!validationResult.IsValid)
                throw new ValidationException(validationResult);

            var category = _mapper.Map<Category>(request.EditCategoryDTO);
            await _categoryRepository.Update(category);
            return Unit.Value;
        }
    }
}
