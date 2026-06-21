
using MediatR;
using MaWeb.Application.DTOs.Grouping;

namespace MaWeb.Application.Features.Grouping.Requests.Commands
{
    public class CreateCategoryCommand : IRequest<int>
    {
        public CreateCategoryDTO CreateCategoryDTO { get; set; }
    }

    public class EditCategoryCommand : IRequest<Unit>
    {
        public int Id { get; set; }
        public EditCategoryDTO EditCategoryDTO { get; set; }
    }

    public class DeleteCategoryByIdCommand : IRequest
    {
        public int Id { get; set; }
    }

    public class DeleteCategoryPermanentByIdCommand : IRequest
    {
        public int Id { get; set; }
    }

    public class DeleteCategoryByEntityCommand : IRequest
    {
        public CategoryDTO CategoryDTO { get; set; }
    }

    public class DeleteCategoryPermanentByEntityCommand : IRequest
    {
        public CategoryDTO CategoryDTO { get; set; }
    }

    public class DeleteManyCategoriesCommand : IRequest
    {
        public IEnumerable<int> EntitiesId;
    }
}
