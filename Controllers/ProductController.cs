using IMS.DTOs.Product;
using IMS.Helpers;
using IMS.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace IMS.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/propducts")]
    public sealed class ProductController : ControllerBase
    {
        private readonly IProductService _productService;
        
        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        /// <summary>Gets all products.</summary>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<List<ProductResponseDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<List<ProductResponseDto>>>> GetAll(CancellationToken cancellationToken)
        {
            var tenantId = User.GetTenantId();
            var products = await _productService.GetAllAsync(tenantId, cancellationToken);
            return Ok(ApiResponse<List<ProductResponseDto>>.Ok(products));
        }

        /// <summary>Gets a product by ID.</summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<List<ProductResponseDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<ProductResponseDto>>> GetById(int id, CancellationToken cancellationToken)
        {
            var tenantId = User.GetTenantId();
            var product = await _productService.GetByIdAsync(id, tenantId, cancellationToken);
            return Ok(ApiResponse<ProductResponseDto>.Ok(product));
        }

        /// <summary>Creates a new product.</summary>
        [Authorize(Roles = "Owner,AdminStaff,OperatorStaff")]
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<List<ProductResponseDto>>), StatusCodes.Status201Created)]
        public async Task<ActionResult<ApiResponse<ProductResponseDto>>> Create([FromBody] ProductCreateDto dto, CancellationToken cancellationToken)
        {
            var tenantId = User.GetTenantId();
            var product = await _productService.CreateAsync(tenantId, dto,cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = product.ProductId}, ApiResponse<ProductResponseDto>.Ok(product, "Product created successfully."));
        }

        /// <summary>Updates a product.</summary>
        [Authorize(Roles = "Owner,AdminStaff,OperatorStaff")]
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<List<ProductResponseDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<ProductResponseDto>>> Update(int id, [FromBody] ProductUpdateDto dto, CancellationToken cancellationToken)
        {
            var actingUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var tenantId = User.GetTenantId();
            var product = await _productService.UpdateAsync(id, tenantId, actingUserId, dto, cancellationToken);
            return Ok(ApiResponse<ProductResponseDto>.Ok(product, "Product updated successfully."));
        }


        /// <summary>Deletes a product.</summary>
        [Authorize(Roles = "Owner,AdminStaff")]
        [HttpDelete("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<List<string>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<string>>> Delete(int id, CancellationToken cancellationToken)
        {
            var tenantId = User.GetTenantId();
            await _productService.DeleteAsync(id, tenantId, cancellationToken);
            return Ok(ApiResponse<string>.Ok(null, "Product deleted successfully"));
        }
    }
}
