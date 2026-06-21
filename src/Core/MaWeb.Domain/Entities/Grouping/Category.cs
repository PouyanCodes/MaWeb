
using MaWeb.Domain.Entities.Blog;
using MaWeb.Domain.Entities.Common;

namespace MaWeb.Domain.Entities.Grouping
{
    public class Category : BaseEntity
    {
        public int ParentId { get; set; }
        public string CategoryType { get; set; }
        public string Slug { get; set; }

        #region Relations

        // Article categories
        public ICollection<ArticleCategory> ArticleCategories { get; set; }

        #endregion

    }
}
