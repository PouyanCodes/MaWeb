
using MediatR;
using MaWeb.Application.DTOs.Shop;

namespace MaWeb.Application.Features.Shop.Requests.Commands
{
    #region Product

    public class CreateProductCommand : IRequest<int>
    {
        public CreateProductDTO CreateProductDTO { get; set; }
    }

    public class EditProductCommand : IRequest<Unit>
    {
        public EditProductDTO EditProductDTO { get; set; }
    }

    public class DeleteProductByIdCommand : IRequest
    {
        public int Id { get; set; }
    }

    public class DeleteProductPermanentByIdCommand : IRequest
    {
        public int Id { get; set; }
    }

    public class DeleteProductByEntityCommand : IRequest
    {
        public ProductDTO ProductDTO { get; set; }
    }

    public class DeleteProductPermanentByEntityCommand : IRequest
    {
        public ProductDTO ProductDTO { get; set; }
    }

    public class DeleteManyProductsCommand : IRequest
    {
        public IEnumerable<int> ProductsId { get; set; }
    }

    public class AddCategoryToProductCommand : IRequest
    {
        public int ProductId { get; set; }
        public int CategoryId { get; set; }
    }

    public class AddCategoriesToProductCommand : IRequest
    {
        public int ProductId { get; set; }
        public IEnumerable<int> CategoryIds { get; set; }
    }

    public class DeleteCategoriesCommand : IRequest
    {
        public int CategoryId { get; set; }
    }

    public class DeleteProductCategoriesCommand : IRequest
    {
        public int ProductId { get; set; }
    }


    #endregion

    #region Order

    public class CreateOrderCommand : IRequest<int>
    {
        public CreateOrderDTO CreateOrdertDTO { get; set; }
    }

    public class EditOrderCommand : IRequest<Unit>
    {
        public EditOrderDTO EditOrderDTO { get; set; }
    }

    public class DeleteOrderByIdCommand : IRequest
    {
        public int Id { get; set; }
    }

    public class DeleteOrderDetailByIdCommand : IRequest
    {
        public int Id { get; set; }
    }

    public class AddOrderDetailsToOrderCommand : IRequest
    {
        public int OrderId { get; set; }
        public List<OrderDetailDTO> OrderDetailDTOs { get; set; }
    }

    #endregion

}
