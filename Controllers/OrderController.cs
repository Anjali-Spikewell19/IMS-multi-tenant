using IMS.DTOs.Order;
using IMS.Helpers;
using IMS.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace IMS.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/orders")]
    public sealed class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;
        public OrderController (IOrderService orderService)
        {
            _orderService = orderService;
        }

        /// <summary>Gets all orders.</summary>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<List<OrderResponseDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<List<OrderResponseDto>>>> GetAll(CancellationToken cancellationToken)
        {
            var orders = await _orderService.GetAllAsync(cancellationToken);
            return Ok(ApiResponse<List<OrderResponseDto>>.Ok(orders));
        }

        /// <summary>Gets an order by ID.</summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<OrderResponseDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<OrderResponseDto>>> GetById(int id, CancellationToken cancellationToken)
        {
            var order = await _orderService.GetByIdAsync(id, cancellationToken);
            return Ok(ApiResponse<OrderResponseDto>.Ok(order));
        }

        /// <summary>Creates a new order.</summary>
        [Authorize(Roles = "Owner,AdminStaff,OperatorStaff")]
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<OrderResponseDto>), StatusCodes.Status201Created)]
        public async Task<ActionResult<ApiResponse<OrderResponseDto>>> Create([FromBody] OrderCreateDto dto, CancellationToken cancellationToken)
        {
            var order = await _orderService.CreateAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = order.OrderId }, ApiResponse<OrderResponseDto>.Ok(order, "Order created successfully."));
        }

        /// <summary>Updates an order.</summary>
        [Authorize(Roles = "Owner,AdminStaff,OperatorStaff")]
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<OrderResponseDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<OrderResponseDto>>> Update(int id, [FromBody] OrderCreateDto dto, CancellationToken cancellationToken)
        {
            var actingUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var order = await _orderService.UpdateAsync(id, actingUserId, dto, cancellationToken);
            return Ok(ApiResponse<OrderResponseDto>.Ok(order, "Order created successfully."));
        }

        /// <summary>Deletes an order.</summary>
        [Authorize(Roles = "Owner,AdminStaff")]
        [HttpDelete("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<string>>> Delete(int id, CancellationToken cancellationToken)
        {
            await _orderService.DeleteAsync(id, cancellationToken);
            return Ok(ApiResponse<string>.Ok(null, "Order deleted successfully."));

        }

    }
}
