
using MaWeb.Domain.Entities.Common;
using MaWeb.Domain.Entities.Grouping;

namespace MaWeb.Domain.Entities.Blog
{
    public class ArticleCategory : BaseId
    {
        public int ArticleId { get; set; }
        public int CategoryId { get; set; }


        // Relations
        public Article Article { get; set; }
        public Category Category { get; set; }
    }
}
