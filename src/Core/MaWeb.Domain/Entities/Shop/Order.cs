
using MaWeb.Domain.Entities.Common;

namespace MaWeb.Domain.Entities.Shop
{
    public class Order : BaseEntity
    {
        public int CustomerId { get; set; }
        public string City { get; set; }
        public string Region { get; set; }
        public string Address { get; set; }
        public int TotalAmount { get; set; }
        public int OrderStatus { get; set; }
        public bool IsFinally { get; set; }
        public string PostalCode { get; set; }


        // Relations
        public List<OrderDetail> OrderDetails { get; set; }
    }
}
