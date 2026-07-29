using IMS.Data.Models;

namespace IMS.Data.Repositories.Interfaces
{
    public interface ITenantRepository
    {
        Task<List<Tenant>> GetAllAsync(CancellationToken cancellationToken);
        Task<Tenant?> GetByIdAsync(int tenantId, CancellationToken cancellationToken);
        Task<bool> EmailExistsAsync(string email, int? excludeTenantID, CancellationToken cancellationToken);
        Task<bool> CompanyNameExistsAsync(string CompanyName, CancellationToken cancellationToken);
        Task AddAsync(Tenant tenant, CancellationToken cancellationToken);
        void Update(Tenant tenant);
    }
}
