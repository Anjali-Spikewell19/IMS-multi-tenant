using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using IMS.Helpers;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using IMS.DTOs.User;
using IMS.Services.Interfaces;

namespace IMS.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        /// <summary>Get All Users</summary>
        [Authorize]
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<List<UserResponseDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<List<UserResponseDto>>>> GetAll(CancellationToken cancellationToken)
        {
            var actingUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var actingRole = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
            var tenantId = User.GetTenantId();
            var users = await _userService.GetAllAsync(actingUserId, tenantId, actingRole, cancellationToken);
            return Ok(ApiResponse<List<UserResponseDto>>.Ok(users));
        }

        /// <summary>Get User By Id</summary>
        [Authorize]
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<List<UserResponseDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<UserResponseDto>>> GetById(int id, CancellationToken cancellationToken)
        {
            var actingUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var actingRole = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
            var tenantId = User.GetTenantId();
            var user = await _userService.GetByIdAsync(id, actingUserId, tenantId, actingRole, cancellationToken);
            return Ok(ApiResponse<UserResponseDto>.Ok(user));
        }

        /// <summary>Create User (Owner/HR only)</summary>
        [Authorize(Roles = "Owner, HR")]
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<UserResponseDto>), StatusCodes.Status201Created)]
        public async Task<ActionResult<ApiResponse<UserResponseDto>>> Create([FromBody] UserCreateDto dto, CancellationToken cancellationToken)
        {
            var actingRole = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
            var tenantId = User.GetTenantId();
            var user = await _userService.CreateAsync(actingRole, tenantId, dto, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = user.UserId }, ApiResponse<UserResponseDto>.Ok(user, "User created successfully"));
        }

        /// <summary>Updates a user. Any authenticated user can update their own profile; Owner/HR can update others.</summary>
        [Authorize]
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<UserResponseDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<UserResponseDto>>> Update(int id, [FromBody] UserUpdateDto dto, CancellationToken cancellationToken)
        {
            var actingUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var actingRole = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
            var tenantId = User.GetTenantId();
            var user = await _userService.UpdateAsync(id, actingUserId, tenantId, actingRole, dto, cancellationToken);
            return Ok(ApiResponse<UserResponseDto>.Ok(user, "User updated successfully"));
        }

        /// <summary>Deletes a user (Owner/HR only).</summary>
        [Authorize(Roles = "Owner,HR")]
        [HttpDelete("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<string>>> Delete(int id, CancellationToken cancellationToken)
        {
            var actingUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var actingRole = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
            var tenantId = User.GetTenantId();
            await _userService.DeleteAsync(id, actingUserId, tenantId, actingRole, cancellationToken);
            return Ok(ApiResponse<string>.Ok(null, "User deleted successfully."));
        }
    }
}
