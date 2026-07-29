using IMS.Data.Models;
using IMS.Exceptions;
using IMS.Helpers;
using IMS.Services.Interfaces;
using IMS.DTOs.Tenant;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IMS.Controllers
{
    [ApiController]
    [Authorize(Roles = "Platform Admin")]
    [Route("api/tenants")]
    public sealed class TenantController : ControllerBase
    {
        private readonly ITenantService _tenantService;
        public TenantController(ITenantService tenantService)
        {
            _tenantService = tenantService;
        }

        /// <summary>Get all tenants</summary>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<List<TenantResponseDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<List<TenantResponseDto>>>> GetAll(CancellationToken cancellationToken)
        {
            var tenants = await _tenantService.GetAllAsync(cancellationToken);
            return Ok(ApiResponse<List<TenantResponseDto>>.Ok(tenants));
        }

        /// <summary>Get tenant by id</summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<TenantResponseDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<TenantResponseDto>>> GetById(int id, CancellationToken cancellationToken)
        {
            var tenant = await _tenantService.GetByIdAsync(id, cancellationToken);
            return Ok(ApiResponse<TenantResponseDto>.Ok(tenant));
        }

        ///<summary>Create tenant</summary>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<TenantResponseDto>), StatusCodes.Status201Created)]
        public async Task<ActionResult<ApiResponse<TenantResponseDto>>> Create([FromBody] TenantCreateDto dto, CancellationToken cancellationToken)
        {
            var tenant = await _tenantService.CreateAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = tenant.TenantId }, ApiResponse<TenantResponseDto>.Ok(tenant, "Tenant created successfully"));
        }

        ///<summary>Update tenant</summary>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<TenantResponseDto>), StatusCodes.Status200OK)]
        public async  Task<ActionResult<ApiResponse<TenantResponseDto>>> Update(int id, [FromBody] TenantUpdateDto dto, CancellationToken cancellationToken)
        {
            var tenant = await _tenantService.UpdateAsync(id, dto, cancellationToken);
            return Ok(ApiResponse<TenantResponseDto>.Ok(tenant, "Tenant updated successfully"));
        }

        [HttpPatch("{id:int}/activate")]
        public async Task<ActionResult<ApiResponse<string>>> Activate(int id, CancellationToken cancellationToken)
        {
            await _tenantService.ActivateAsync(id, cancellationToken);
            return Ok(ApiResponse<string>.Ok(null, "Tenant Activated Successfullt"));
        }

        [HttpPatch("{id:int}/deactivate")]
        public async Task<ActionResult<ApiResponse<string>>> Deactivate(int id, CancellationToken cancellationToken)
        {
            await _tenantService.DeactivateAsync(id, cancellationToken);
            return Ok(ApiResponse<string>.Ok(null, "Tenant deactivated Successfullt"));
        }
    }
}
