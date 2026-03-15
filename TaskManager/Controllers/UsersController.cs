using Application.Features.Users.Commands;
using Application.Features.Users.Queries;
using Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TaskManager.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public UsersController(IMediator mediator) => _mediator = mediator;

        /// <summary>Get all users — Admin only</summary>
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new GetUsersQuery());
            return Ok(result);
        }

        /// <summary>Get a user by ID — Admin and Manager</summary>
        [HttpGet("{id:int}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _mediator.Send(new GetUserByIdQuery(id));
            return result.IsSuccess
                ? Ok(result.Value)
                : NotFound(new { error = result.Error });
        }

        /// <summary>Get own profile — any authenticated user</summary>
        [HttpGet("me")]
        public async Task<IActionResult> GetMe()
        {
            // Resolved from JWT claims via ICurrentUserService in the handler
            var userId = int.Parse(User.FindFirst(
                System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)?.Value ?? "0");

            var result = await _mediator.Send(new GetUserByIdQuery(userId));
            return result.IsSuccess
                ? Ok(result.Value)
                : NotFound(new { error = result.Error });
        }

        /// <summary>Update a user's role — Admin only</summary>
        [HttpPatch("{id:int}/role")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateRole(int id, [FromBody] UpdateRoleRequest request)
        {
            var result = await _mediator.Send(new UpdateUserRoleCommand(id, request.NewRole));
            return result.IsSuccess
                ? NoContent()
                : BadRequest(new { error = result.Error });
        }

        /// <summary>Deactivate a user account — Admin only</summary>
        [HttpPatch("{id:int}/deactivate")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Deactivate(int id)
        {
            var result = await _mediator.Send(new DeactivateUserCommand(id));
            return result.IsSuccess
                ? NoContent()
                : BadRequest(new { error = result.Error });
        }

        /// <summary>Reactivate a user account — Admin only</summary>
        [HttpPatch("{id:int}/reactivate")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Reactivate(int id)
        {
            var result = await _mediator.Send(new ReactivateUserCommand(id));
            return result.IsSuccess
                ? NoContent()
                : BadRequest(new { error = result.Error });
        }
    }

    public record UpdateRoleRequest(UserRole NewRole);
}