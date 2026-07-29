using IMS.Data.Models;

namespace IMS.Data.Repositories.Interfaces
{
    public interface IOrderRepository
    {
        Task<List<Order>> GetAllAsync(CancellationToken cancellationToken);
        Task<Order?> GetByIdAsync(int orderId, CancellationToken cancellationToken);
        Task AddAsync(Order order, CancellationToken cancellationToken);
        Task<Order?> GetByIdWithItemsAsync(int orderId, CancellationToken cancellationToken);
        void RemoveOrderItems(IEnumerable<OrderItem> items);
        void Update(Order order);
        void Remove(Order order);
    }
}
