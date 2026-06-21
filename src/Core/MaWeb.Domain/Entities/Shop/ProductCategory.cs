
using MaWeb.Domain.Entities.Common;
using MaWeb.Domain.Entities.Grouping;
using System.ComponentModel.DataAnnotations;

namespace MaWeb.Domain.Entities.Shop
{
    public class ProductCategory : BaseId
    {
        public int ProductId { get; set; }
        public int CategoryId { get; set; }


        // Relations
        public Product Product { get; set; }
        public Category Category { get; set; }
    }
}
