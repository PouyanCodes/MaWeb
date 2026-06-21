
using MediatR;
using MaWeb.Application.DTOs.Shop;

namespace MaWeb.Application.Features.Shop.Requests.Queries
{
    #region Product

    public class GetProductByIdRequest : IRequest<ProductDTO>
    {
        public int Id { get; set; }
    }

    public class GetProductByUrlRequest : IRequest<ProductDTO>
    {
        public string Url { get; set; }
    }

    public class GetProductsRequest : IRequest<IEnumerable<ProductDTO>>
    {

    }

    public class GetProductsByFilterRequest : IRequest<IEnumerable<ProductDTO>>
    {
        public string Filter { get; set; }
        public string? Brand { get; set; }
        public int? CategoryId { get; set; }
        public int Page { get; set; }
        public int Take { get; set; }
    }

    public class GetProductsByCategoryIdRequest : IRequest<IEnumerable<ProductDTO>>
    {
        public int CategoryId { get; set; }
    }

    public class GetProductsByCategorySlugRequest : IRequest<IEnumerable<ProductDTO>>
    {
        public string Slug { get; set; }
    }

    public class GetProductCategoriesRequest : IRequest<IEnumerable<int>>
    {
        public int ProductId { get; set; }
    }

    public class GetOwnerProductsRequest : IRequest<IEnumerable<ProductDTO>>
    {
        public int OwnerId { get; set; }
        public int Count { get; set; }
    }

    public class CheckProductOwnerRequest : IRequest<bool>
    {
        public int OwnerId { get; set; }
        public int ProductId { get; set; }
    }

    public class ProductExistsByIdRequest : IRequest<bool>
    {
        public int Id { get; set; }
    }

    public class ProductExistsByUrlRequest : IRequest<bool>
    {
        public string Url { get; set; }
    }

    public class HasCategoryRequest : IRequest<bool>
    {
        public int ProductId { get; set; }
    }

    public class MatchIdWithUrlRequest : IRequest<bool>
    {
        public int Id { get; set; }
        public string Url { get; set; }
    }

    #endregion

    #region Order

    public class GetOrderByIdRequest : IRequest<OrderDTO>
    {
        public int Id { get; set; }
    }

    public class GetOrdersRequest : IRequest<IEnumerable<OrderDTO>>
    {

    }

    public class GetPaidOrdersRequest : IRequest<IEnumerable<OrderDTO>>
    {

    }

    public class GetOrderDetailsRequest : IRequest<IEnumerable<OrderDetailDTO>>
    {
        public int orderId { get; set; }
    }

    public class OrderExistsByIdRequest : IRequest<bool>
    {
        public int Id { get; set; }
    }

    #endregion

}
