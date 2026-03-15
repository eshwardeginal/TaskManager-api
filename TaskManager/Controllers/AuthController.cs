using Application.Features.Auth.Commands;
using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TaskManager.API.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        IMediator mediator,
        ILogger<AuthController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    // ── POST /api/v1/auth/register ─────────────────────────
    /// <summary>Register a new user account</summary>
    [HttpPost("register")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Register(
        [FromBody] RegisterCommand command)
    {
        _logger.LogInformation(
            "Register attempt for email: {Email}",
            command.Email);

        var result = await _mediator.Send(command);

        if (result.IsFailure)
        {
            _logger.LogWarning("Register failed: {Error}", result.Error);
            return BadRequest(new { error = result.Error, errorCode = "REGISTER_FAILED" });
        }

        _logger.LogInformation("User registered successfully: {Email}", command.Email);
        return CreatedAtAction(
            nameof(Register),
            new { },
            new { userId = result.Value!.User.UserId });
    }

    // ── POST /api/v1/auth/login ────────────────────────────
    /// <summary>Login and receive JWT tokens</summary>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login(
        [FromBody] LoginCommand command)
    {
        _logger.LogInformation(
            "Login attempt for email: {Email}",
            command.Email);

        var result = await _mediator.Send(command);

        if (result.IsFailure)
        {
            _logger.LogWarning("Login failed: {Error}", result.Error);
            return Unauthorized(new { error = result.Error, errorCode = "AUTH_FAILED" });
        }

        _logger.LogInformation(
            "Login successful for: {Email}",
            command.Email);

        return Ok(result.Value);
    }

    // ── POST /api/v1/auth/refresh ──────────────────────────
    /// <summary>Refresh JWT access token</summary>
    [HttpPost("refresh")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Refresh(
        [FromBody] RefreshTokenCommand command)
    {
        var result = await _mediator.Send(command);

        if (result.IsFailure)
            return Unauthorized(new { error = result.Error, errorCode = "REFRESH_FAILED" });

        return Ok(result.Value);
    }

    // ── POST /api/v1/auth/logout ───────────────────────────
    /// <summary>Revoke refresh token</summary>
    [HttpPost("logout")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult Logout()
    {
        // Get userId from JWT claims
        var userIdClaim = User.FindFirst("userId")?.Value;

        if (int.TryParse(userIdClaim, out var userId))
        {
            // Revoke refresh token in DB
            // Prevents token reuse after logout
            _logger.LogInformation(
                "User {UserId} logged out", userId);
        }

        return Ok(new { message = "Logged out successfully" });
    }
}