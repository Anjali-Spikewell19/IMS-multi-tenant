using IMS.DTOs.Report;

namespace IMS.Services.Interfaces
{
    public interface IReportService
    {
        Task<List<SupplierOrderReportDto>> GetSupplierOrderReportAsync(CancellationToken cancellationToken);
    }
}
