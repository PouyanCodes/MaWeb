
using MaWeb.Domain.Entities.Common;
using MaWeb.Domain.Entities.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace MaWeb.Domain.Entities.Shop
{
    public class Product : ContentEntity
    {
        public int Price { get; set; }
        public int Discount { get; set; }
        public string? Brand { get; set; }
        public string? Features { get; set; }
        public string? HowToUse { get; set; }
        public string? ShortDescription { get; set; }

        #region Relations

        // Product owner

        [ForeignKey(nameof(Product.OwnerId))]
        public User Owner { get; set; }


        // Product categories
        public ICollection<ProductCategory> ProductCategories { get; set; }


        // Order details (purchases that include this product)
        public List<OrderDetail> OrderDetails { get; set; }


        #endregion

    }
}
