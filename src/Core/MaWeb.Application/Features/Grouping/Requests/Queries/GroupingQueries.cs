
using MediatR;
using MaWeb.Application.DTOs.Grouping;

namespace MaWeb.Application.Features.Grouping.Requests.Queries
{
    public class GetCategoryByIdRequest : IRequest<CategoryDTO>
    {
        public int Id { get; set; }
    }

    public class GetCategoriesRequest : IRequest<IEnumerable<CategoryDTO>>
    {

    }

    public class GetMainCategoriesRequest : IRequest<IEnumerable<CategoryDTO>>
    {

    }

    public class GetSubCategoriesRequest : IRequest<IEnumerable<CategoryDTO>>
    {
        public int CategoryId { get; set; }
    }

    public class GetCategoriesByTypeRequest : IRequest<IEnumerable<CategoryDTO>>
    {
        public string CategoryType { get; set; }
    }

    public class CategoryExistsByIdRequest : IRequest<bool>
    {
        public int Id { get; set; }
    }

    public class CategoryExistsBySlugRequest : IRequest<bool>
    {
        public string Slug { get; set; }
    }

    public class MatchIdWithSlugRequest : IRequest<bool>
    {
        public int Id { get; set; }
        public string Slug { get; set; }
    }
}
