
using MediatR;
using AutoMapper;
using MaWeb.Application.Exceptions;
using MaWeb.Domain.Entities.Grouping;
using MaWeb.Application.Validators.Grouping;
using MaWeb.Application.Contracts.Persistence.Grouping;
using MaWeb.Application.Features.Grouping.Requests.Commands;

namespace MaWeb.Application.Features.Grouping.Handlers.Commands
{
    public class CreateCategoryCommandHandler :
        IRequestHandler<CreateCategoryCommand, int>
    {
        private readonly IMapper _mapper;
        private readonly ICategoryRepository _categoryRepository;

        public CreateCategoryCommandHandler(IMapper mapper, ICategoryRepository categoryRepository)
        {
            _mapper = mapper;
            _categoryRepository = categoryRepository;
        }

        public async Task<int> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
        {
            var validator = new CreateCategoryValidator();
            var validationResult = await validator.ValidateAsync(request.CreateCategoryDTO);

            if (!validationResult.IsValid)
                throw new ValidationException(validationResult);

            var category = _mapper.Map<Category>(request.CreateCategoryDTO);
            return await _categoryRepository.Add(category);
        }
    }
}
