using IMS.Helpers;
using IMS.DTOs.Report;
using IMS.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InventoryMS.Controllers;

[ApiController]
[Route("api/reports")]
[Authorize(Roles = "Owner")]
public sealed class ReportController : ControllerBase
{
    private readonly IReportService _reportingService;

    public ReportController(IReportService reportingService)
    {
        _reportingService = reportingService;
    }

    /// <summary>Gets the supplier order summary report.</summary>
    [HttpGet("supplier-orders")]
    [ProducesResponseType(typeof(ApiResponse<List<SupplierOrderReportDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<List<SupplierOrderReportDto>>>> GetSupplierOrders(CancellationToken cancellationToken)
    {
        var report = await _reportingService.GetSupplierOrderReportAsync(cancellationToken);
        return Ok(ApiResponse<List<SupplierOrderReportDto>>.Ok(report));
    }
}
