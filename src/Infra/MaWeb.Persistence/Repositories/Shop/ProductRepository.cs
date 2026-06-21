
using MaWeb.Domain.Entities.Shop;
using Microsoft.EntityFrameworkCore;
using MaWeb.Application.Contracts.Persistence.Shop;

namespace MaWeb.Persistence.Repositories.Shop
{
    public class ProductRepository :
       ContentRepository<Product>, IProductRepository
    {
        private readonly DataBaseContext _context;

        public ProductRepository(DataBaseContext context) : base(context)
        {
            _context = context;
        }

        #region Grouping

        public async Task AddCategoryToProduct(int productId, int categoryId)
        {
            var productCategory = new ProductCategory()
            {
                ProductId = productId,
                CategoryId = categoryId
            };

            await _context.ProductCategories.AddAsync(productCategory);
            await _context.SaveChangesAsync();
        }

        public async Task AddCategoriesToProduct(int productId, IEnumerable<int> categoryIds)
        {
            var productCategories = categoryIds.Select(categoryId => new ProductCategory
            {
                ProductId = productId,
                CategoryId = categoryId
            }).ToList();

            await _context.ProductCategories.AddRangeAsync(productCategories);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Product>> GetByCategory(int categoryId)
        {
            return await _context.Products
                    .Where(p => p.ProductCategories
                    .Any(pc => pc.Category.Id == categoryId)).ToListAsync();
        }

        public async Task<IEnumerable<Product>> GetByCategory(string slug)
        {
            return await _context.Products
                     .Where(p => p.ProductCategories
                     .Any(pc => pc.Category.Slug == slug)).ToListAsync();
        }

        public async Task<IEnumerable<int>> GetProductCategories(int productId)
        {
            return await _context.ProductCategories
              .Where(c => c.ProductId == productId)
              .Select(c => c.CategoryId).ToListAsync();
        }

        public async Task DeleteCategories(int categoryId)
        {
            var categories = await _context.ProductCategories
               .Where(c => c.CategoryId == categoryId).ToListAsync();

            _context.ProductCategories.RemoveRange(categories);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteProductCategories(int productId)
        {
            var categories = await _context.ProductCategories
                .Where(c => c.ProductId == productId).ToListAsync();

            _context.ProductCategories.RemoveRange(categories);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> HasCategory(int productId)
        {
            return await _context.ProductCategories
           .AnyAsync(pc => pc.ProductId == productId);
        }

        #endregion

        #region Order 

        public async Task<Order> GetOrderById(int id)
        {
            return await _context.Orders.FindAsync(id);
        }

        public async Task<List<Order>> GetAllOrders()
        {
            return await _context.Orders.ToListAsync();
        }

        public async Task<List<Order>> GetPaidOrders()
        {
            return await _context.Orders.Where(o => o.IsFinally).ToListAsync();
        }

        public async Task<List<OrderDetail>> GetOrderDetails(int orderId)
        {
            return await _context.OrderDetails.Where(o => o.OrderId == orderId).ToListAsync();
        }

        public async Task<int> CreateOrder(Order order)
        {
            await _context.Orders.AddAsync(order);
            await _context.SaveChangesAsync();
            return order.Id;
        }

        public async Task EditOrder(Order order)
        {
            _context.Orders.Entry(order).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteOrder(int id)
        {
            var order = await GetOrderById(id);
            order.IsDeleted = true;
            await EditOrder(order);
        }

        public async Task DeleteOrderDetail(int id)
        {
            var orderDetail = await _context.OrderDetails.FindAsync(id);
            orderDetail.IsDeleted = true;
            _context.OrderDetails.Entry(orderDetail).State = EntityState.Modified;
            _context.SaveChangesAsync();
        }

        public async Task AddOrderDetailsToOrder(int orderId, List<OrderDetail> orderDetails)
        {
            foreach (var orderDetail in orderDetails)
                orderDetail.OrderId = orderId;

            await _context.OrderDetails.AddRangeAsync(orderDetails);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> OrderExistsById(int id)
        {
            return await _context.Orders.AnyAsync(o => o.Id == id);
        }

        #endregion

    }
}

