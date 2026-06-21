
using MaWeb.Application.DTOs.Common;

namespace MaWeb.Application.DTOs.Grouping
{
    public class BaseCategoryDTO : BaseDTO
    {
        public int ParentId { get; set; }
        public string CategoryType { get; set; }
        public string Slug { get; set; }
    }

    public class CreateCategoryDTO : BaseCategoryDTO
    {

    }

    public class CategoryDTO : BaseCategoryDTO
    {
        public int Id { get; set; }
    }

    public class EditCategoryDTO : BaseCategoryDTO
    {
        public int Id { get; set; }
    }
}
