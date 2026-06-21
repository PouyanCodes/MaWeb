
using MaWeb.Domain.Entities.Shop;
using MaWeb.Application.DTOs.Shop;

namespace MaWeb.Application.Contracts.Persistence.Shop
{
    public interface IProductRepository : IContentRepository<Product>
    {
        // Grouping 

        Task AddCategoryToProduct(int productId, int categoryId);
        Task AddCategoriesToProduct(int productId, IEnumerable<int> categoryIds);
        Task<IEnumerable<Product>> GetByCategory(int categoryId);
        Task<IEnumerable<Product>> GetByCategory(string slug);
        Task<IEnumerable<int>> GetProductCategories(int productId);
        Task DeleteCategories(int categoryId);
        Task DeleteProductCategories(int productId);
        Task<bool> HasCategory(int productId);


        // Order

        Task<Order> GetOrderById(int id);
        Task<List<Order>> GetAllOrders();
        Task<List<Order>> GetPaidOrders();
        Task<List<OrderDetail>> GetOrderDetails(int orderId);
        Task<int> CreateOrder(Order order);
        Task EditOrder(Order order);
        Task DeleteOrder(int id);
        Task DeleteOrderDetail(int id);
        Task AddOrderDetailsToOrder(int orderId, List<OrderDetail> orderDetails);
        Task<bool> OrderExistsById(int id);
    }
}
