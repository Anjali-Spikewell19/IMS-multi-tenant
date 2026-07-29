using IMS.DTOs.Report;
using IMS.Services.Interfaces;
using IMS.Data.Repositories.Interfaces;

namespace IMS.Services
{
    public sealed class ReportService : IReportService
    {
        private readonly IReportRepository _reportRepository;

        public ReportService(IReportRepository reportRepository)
        {
            _reportRepository = reportRepository;
        }

        public Task<List<SupplierOrderReportDto>> GetSupplierOrderReportAsync(CancellationToken cancellationToken) =>
            _reportRepository.GetSupplierOrderReportAsync(cancellationToken);
    }
}
