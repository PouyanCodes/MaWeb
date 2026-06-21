
using MediatR;
using AutoMapper;
using MaWeb.Domain.Entities.Grouping;
using MaWeb.Application.Contracts.Persistence.Grouping;
using MaWeb.Application.Features.Grouping.Requests.Commands;

namespace MaWeb.Application.Features.Grouping.Handlers.Commands
{
    public class DeleteCategoryPermanentByEntityCommandHandler :
        IRequestHandler<DeleteCategoryPermanentByEntityCommand>
    {
        private readonly IMapper _mapper;
        private readonly ICategoryRepository _categoryRepository;

        public DeleteCategoryPermanentByEntityCommandHandler(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<Unit> Handle(DeleteCategoryPermanentByEntityCommand request, CancellationToken cancellationToken)
        {
            var category = _mapper.Map<Category>(request);
            await _categoryRepository.Delete(category);
            return Unit.Value;
        }
    }
}