using IMS.Data.Models;
using IMS.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace IMS.Data.Repositories
{
    public sealed class SupplierRepository : ISupplierRepository
    {
        private readonly AppDbContext _dbContext;

        public SupplierRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public Task<List<Supplier>> GetAllAsync(CancellationToken cancellationToken) =>
            _dbContext.Suppliers
                .AsNoTracking()
                .OrderBy(s => s.SupplierId)
                .ToListAsync();

        public Task<Supplier?> GetByIdAsync(int supplierId, CancellationToken cancellationToken) =>
            _dbContext.Suppliers
            .FirstOrDefaultAsync(s => s.SupplierId == supplierId, cancellationToken);

        public Task<bool> EmailExistsAsync(string email, int? excludeSupplierID, CancellationToken cancellationToken) =>
            _dbContext.Suppliers
            .AnyAsync(s => 
            s.Email.ToLower() == email.ToLower() && (!excludeSupplierID.HasValue || s.SupplierId != excludeSupplierID.Value), cancellationToken);

        public Task AddAsync(Supplier supplier, CancellationToken cancellationToken) =>
            _dbContext.Suppliers
            .AddAsync(supplier, cancellationToken).AsTask();


        public void Update(Supplier supplier) =>
            _dbContext.Suppliers.Update(supplier);

        public void Remove(Supplier supplier) =>
            _dbContext.Suppliers.Remove(supplier);
    }
}
