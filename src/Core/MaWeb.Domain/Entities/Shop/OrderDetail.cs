
using MaWeb.Domain.Entities.Common;

namespace MaWeb.Domain.Entities.Shop
{
    public class OrderDetail : BaseEntity
    {
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public int Count { get; set; }
        public int Price { get; set; }


        // Relations
        public Order Order { get; set; }
        public Product Product { get; set; }
    }
}
