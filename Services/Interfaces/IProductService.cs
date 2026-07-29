using IMS.DTOs.Product;

namespace IMS.Services.Interfaces
{
    public interface IProductService
    {
        Task<List<ProductResponseDto>> GetAllAsync(CancellationToken cancellationToken);
        Task<ProductResponseDto> GetByIdAsync(int productId, CancellationToken cancellationToken);
        Task<ProductResponseDto> CreateAsync(ProductCreateDto dto, CancellationToken cancellationToken);
        Task<ProductResponseDto> UpdateAsync(int productId, int actingUserId, ProductUpdateDto dto, CancellationToken cancellationToken);
        Task DeleteAsync(int ProductId, CancellationToken cancellationToken);
    }
}
