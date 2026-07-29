using IMS.Data.Models;
using IMS.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace IMS.Data.Repositories
{
    public sealed class TenantRepository : ITenantRepository
    {
        private readonly AppDbContext _dbContext;
        public TenantRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public Task<List<Tenant>> GetAllAsync(CancellationToken cancellationToken) =>
            _dbContext.Tenants
                .AsNoTracking()
                .OrderBy(t => t.TenantId)
                .ToListAsync();

        public Task<Tenant?> GetByIdAsync(int tenantId, CancellationToken cancellationToken) =>
            _dbContext.Tenants
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.TenantId == tenantId, cancellationToken);

        public Task<bool> EmailExistsAsync(string email, int? excludeTenantID, CancellationToken cancellationToken) =>
            _dbContext.Tenants
                .AnyAsync(t => t.Email.ToLower() == email.ToLower() && (!excludeTenantID.HasValue || t.TenantId != excludeTenantID.Value), cancellationToken);

        public Task<bool> CompanyNameExistsAsync(string CompanyName, CancellationToken cancellationToken) =>
            _dbContext.Tenants
                .AnyAsync(t => t.CompanyName.ToLower() == CompanyName.ToLower(), cancellationToken);

        public Task AddAsync(Tenant tenant, CancellationToken cancellationToken) =>
            _dbContext.Tenants.AddAsync(tenant, cancellationToken).AsTask();
        public void Update(Tenant tenant) => _dbContext.Tenants.Update(tenant);
    }
}
