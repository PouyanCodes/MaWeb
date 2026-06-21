
using MediatR;
using AutoMapper;
using MaWeb.Domain.Entities.Grouping;
using MaWeb.Application.Contracts.Persistence.Grouping;
using MaWeb.Application.Features.Grouping.Requests.Commands;

namespace MaWeb.Application.Features.Grouping.Handlers.Commands
{
    public class DeleteCategoryByEntityCommandHandler :
        IRequestHandler<DeleteCategoryByEntityCommand>
    {
        private readonly IMapper _mapper;
        private readonly ICategoryRepository _categoryRepository;

        public DeleteCategoryByEntityCommandHandler(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<Unit> Handle(DeleteCategoryByEntityCommand request, CancellationToken cancellationToken)
        {
            var category = _mapper.Map<Category>(request.CategoryDTO);
            await _categoryRepository.Delete(category);
            return Unit.Value;
        }
    }
}