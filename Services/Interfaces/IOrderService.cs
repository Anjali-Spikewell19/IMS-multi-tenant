using IMS.DTOs.Order;
using IMS.DTOs.Product;

namespace IMS.Services.Interfaces
{
    public interface IOrderService
    {
        Task<List<OrderResponseDto>> GetAllAsync(CancellationToken cancellationToken);
        Task<OrderResponseDto> GetByIdAsync(int OrderId, CancellationToken cancellationToken);
        Task<OrderResponseDto> CreateAsync(OrderCreateDto dto, CancellationToken cancellationToken);
        Task<OrderResponseDto> UpdateAsync(int ProductId, int actingUserId, OrderCreateDto dto, CancellationToken cancellationToken);
        Task DeleteAsync(int OrderId, CancellationToken cancellationToken);
    }
}
