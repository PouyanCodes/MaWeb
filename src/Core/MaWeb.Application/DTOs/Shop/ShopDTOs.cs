
using MaWeb.Application.DTOs.Common;

namespace MaWeb.Application.DTOs.Shop
{
    #region Product

    public class BaseProductDTO : ContentDTO
    {
        public int Price { get; set; }
        public int Discount { get; set; }
        public string? Brand { get; set; }
        public string? Features { get; set; }
        public string? HowToUse { get; set; }
        public string? ShortDescription { get; set; }
    }

    public class CreateProductDTO : BaseProductDTO
    {

    }

    public class ProductDTO : BaseProductDTO
    {
        public int Id { get; set; }
        public DateTime CreateDate { get; set; }
    }

    public class EditProductDTO : BaseProductDTO
    {
        public int Id { get; set; }
    }

    #endregion

    #region Order

    public class BaseOrderDTO : BaseDTO
    {
        public int CustomerId { get; set; }
        public string City { get; set; }
        public string Region { get; set; }
        public string Address { get; set; }
        public int TotalAmount { get; set; }
        public int OrderStatus { get; set; }
        public bool IsFinally { get; set; }
        public string PostalCode { get; set; }
    }

    public class CreateOrderDTO : BaseOrderDTO
    {

    }

    public class OrderDTO : BaseOrderDTO
    {
        public int Id { get; set; }
        public DateTime CreateDate { get; set; }
    }

    public class EditOrderDTO : BaseOrderDTO
    {
        public int Id { get; set; }
    }

    #endregion

    #region Order Detail

    public class BaseOrderDetailDTO : BaseDTO
    {
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public int Count { get; set; }
        public int Price { get; set; }
    }

    public class OrderDetailDTO : BaseOrderDetailDTO
    {
        public int Id { get; set; }
        public DateTime CreateDate { get; set; }
    }

    #endregion

}
