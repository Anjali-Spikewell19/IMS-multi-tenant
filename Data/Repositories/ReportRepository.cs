using IMS.DTOs.Report;
using Microsoft.EntityFrameworkCore;
using IMS.Data.Repositories.Interfaces;

namespace IMS.Data.Repositories
{
    public sealed class ReportRepository : IReportRepository
    {
        private readonly AppDbContext _dbContext;

        public ReportRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<SupplierOrderReportDto>> GetSupplierOrderReportAsync(CancellationToken cancellationToken)
        {
            var rows = await _dbContext.SupplierOrderResults
                .FromSqlRaw("EXEC dbo.sp_GetSupplierOrderReport")
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            return rows.Select(row => new SupplierOrderReportDto
            {
                SupplierName = row.SupplierName,
                TotalQuantityOrdered = row.TotalQuantityOrdered,
                TotalOrderValue = row.TotalOrderValue
            }).ToList();
        }
    }

}
