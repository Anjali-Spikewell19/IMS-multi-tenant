using IMS.DTOs.Supplier;
using IMS.Helpers;
using IMS.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace IMS.Controllers
{
    [ApiController]
    [Route("api/suppliers")]
    [Authorize]
    public sealed class SupplierController : ControllerBase
    {
        private readonly ISupplierService _suppplierService;
        public SupplierController(ISupplierService supplierService)
        {
            _suppplierService = supplierService;
        }

        /// <summary>Get All Suppliers</summary>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<List<SupplierResponseDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<List<SupplierResponseDto>>>> GetAll(CancellationToken cancellationToken)
        {
            var suppliers = await _suppplierService.GetAllAsync(cancellationToken);
            return Ok(ApiResponse<List<SupplierResponseDto>>.Ok(suppliers));
        }

        /// <summary>Get Suppliers By Id</summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<List<SupplierResponseDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<SupplierResponseDto>>> GetById(int id, CancellationToken cancellationToken)
        {
            var supplier = await _suppplierService.GetByIdAsync(id,cancellationToken);
            return Ok(ApiResponse<SupplierResponseDto>.Ok(supplier));
        }

        /// <summary>Create new Supplier</summary>
        [Authorize(Roles = "Owner,AdminStaff,OperatorStaff")]
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<List<SupplierResponseDto>>), StatusCodes.Status201Created)]
        public async Task<ActionResult<ApiResponse<SupplierResponseDto>>> Create([FromBody] SupplierCreateDto dto, CancellationToken cancellationToken)
        {
            var supplier = await _suppplierService.CreateAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = supplier.SupplierId }, ApiResponse<SupplierResponseDto>.Ok(supplier, "Supplier created..."));
        }

        /// <summary>Update Supplier</summary>
        [Authorize(Roles = "Owner,AdminStaff,OperatorStaff")]
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<List<SupplierResponseDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<SupplierResponseDto>>> Update(int id, [FromBody] SupplierUpdateDto dto, CancellationToken cancellationToken)
        {
            var actingUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var supplier = await _suppplierService.UpdateAsync(id, actingUserId, dto, cancellationToken);
            return Ok(ApiResponse<SupplierResponseDto>.Ok(supplier, "Supplier updated..."));
        }

        ///<summary>Delete Supplier</summary>
        [Authorize(Roles = "Owner,AdminStaff")]
        [HttpDelete("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<List<string>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<string>>> Delete(int id, CancellationToken cancellationToken)
        {
            await _suppplierService.DeleteAsync(id, cancellationToken);
            return Ok(ApiResponse<string>.Ok(null, "Supplier deleted..."));
        }
    }
}
