using IMS.DTOs.Tenant;

namespace IMS.Services.Interfaces
{
    public interface ITenantService
    {
        Task<List<TenantResponseDto>> GetAllAsync(CancellationToken cancellationToken);
        Task<TenantResponseDto> GetByIdAsync(int id, CancellationToken cancellationToken);
        Task<TenantResponseDto> CreateAsync(TenantCreateDto dto, CancellationToken cancellationToken);
        Task<TenantResponseDto> UpdateAsync(int id, TenantUpdateDto dto, CancellationToken cancellationToken);
        Task ActivateAsync(int id, CancellationToken cancellationToken);
        Task DeactivateAsync(int id, CancellationToken cancellationToken);
    }
}
