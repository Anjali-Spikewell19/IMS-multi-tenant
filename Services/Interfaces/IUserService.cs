using IMS.DTOs.User;

namespace IMS.Services.Interfaces
{
    public interface IUserService
    {
        Task<List<UserResponseDto>> GetAllAsync(int actingUserId, int tenantId, string actingRole, CancellationToken cancellationToken);

        Task<UserResponseDto> GetByIdAsync(int userId, int tenantId, int actingUserId, string actingRole, CancellationToken cancellationToken);

        Task<UserResponseDto> CreateAsync(string actingRole, int tenantId, UserCreateDto dto, CancellationToken cancellationToken);

        Task<UserResponseDto> UpdateAsync(int userId, int tenantId, int actingUserId, string actingRole, UserUpdateDto dto, CancellationToken cancellationToken);

        Task DeleteAsync(int userId, int tenantId, int actingUserId, string actingRole, CancellationToken cancellationToken);
    }
}
