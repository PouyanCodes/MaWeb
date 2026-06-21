
using MaWeb.Domain.Entities.Common;
using MaWeb.Domain.Entities.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace MaWeb.Domain.Entities.Blog
{
    public class Article : ContentEntity
    {
        public string? Introduction { get; set; }
        public string? Body { get; set; }

        #region Relations

        // Article owner

        [ForeignKey(nameof(Article.OwnerId))]
        public User Owner { get; set; }


        // Article categories
        public ICollection<ArticleCategory> ArticleCategories { get; set; }

        #endregion

    }
}
