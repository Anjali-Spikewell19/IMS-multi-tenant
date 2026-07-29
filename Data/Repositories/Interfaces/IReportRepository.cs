using IMS.DTOs.Report;

namespace IMS.Data.Repositories.Interfaces
{
    public interface IReportRepository
    {
        Task<List<SupplierOrderReportDto>> GetSupplierOrderReportAsync(CancellationToken cancellationToken);
    }
}
