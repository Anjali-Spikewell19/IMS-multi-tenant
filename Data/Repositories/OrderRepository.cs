using IMS.Data.Models;
using IMS.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace IMS.Data.Repositories
{
    public sealed class OrderRepository : IOrderRepository
    {
        private readonly AppDbContext _dbContext;

        public OrderRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public Task<List<Order>> GetAllAsync(CancellationToken cancellationToken) =>
            _dbContext.Orders
            .AsNoTracking()
            .Include(o => o.User)
            .Include(o => o.OrderItems)
            .ThenInclude(o => o.Product)
            .OrderBy(o => o.OrderId)
            .ToListAsync(cancellationToken);

        public Task<Order?> GetByIdAsync(int orderId, CancellationToken cancellationToken) =>
            _dbContext.Orders
            .AsNoTracking()
            .Include(o => o.User)
            .Include(o => o.OrderItems)
            .ThenInclude(o => o.Product)
            .FirstOrDefaultAsync(o => o.OrderId == orderId, cancellationToken);

        public Task AddAsync(Order order, CancellationToken cancellationToken) =>
            _dbContext.Orders.AddAsync(order, cancellationToken).AsTask();

        public Task<Order?> GetByIdWithItemsAsync(int orderId, CancellationToken cancellationToken) =>
            _dbContext.Orders
            .Include(o => o.OrderItems)
            .ThenInclude(o => o.Product)
            .FirstOrDefaultAsync(o => o.OrderId == orderId, cancellationToken);

        public void RemoveOrderItems(IEnumerable<OrderItem> items) =>
            _dbContext.OrderItems.RemoveRange(items);

        public void Update(Order order) =>
            _dbContext.Orders.Update(order);

        public void Remove(Order order) =>
            _dbContext.Orders.Remove(order);
    }
}
