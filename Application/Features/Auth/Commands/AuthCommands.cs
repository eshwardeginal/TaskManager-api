using Application.Common.Models;
using Application.DTOs;
using Domain.Interfaces;
using Domain.Services;
using MediatR;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Application.Features.Auth.Commands
{
    public record RegisterCommand(
        string FirstName,
        string LastName,
        string Email,
        string Password
    ) : IRequest<Result<AuthResponseDto>>;

    public record LoginCommand(
        string Email,
        string Password
    ) : IRequest<Result<AuthResponseDto>>;

    public record RefreshTokenCommand(
        string AccessToken,
        string RefreshToken
    ) : IRequest<Result<AuthResponseDto>>;

    public class RegisterCommandHandler : IRequestHandler<RegisterCommand, Result<AuthResponseDto>>
    {
        private readonly IUserRepository _users;
        private readonly ITokenService _token;

        public RegisterCommandHandler(IUserRepository users, ITokenService token)
        {
            _users = users;
            _token = token;
        }

        public async Task<Result<AuthResponseDto>> Handle(RegisterCommand cmd, CancellationToken ct)
        {
            // Ensure email is unique
            if (await _users.ExistsAsync(cmd.Email))
                return Result<AuthResponseDto>.Failure("An account with this email already exists.");

            var user = new Domain.Entities.User
            {
                FirstName = cmd.FirstName,
                LastName = cmd.LastName,
                Email = cmd.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(cmd.Password),
                Role = Domain.Enums.UserRole.Member,
                TeamId = null,
                IsActive = true,
                RefreshToken = _token.GenerateRefreshToken(),
                RefreshTokenExpiry = DateTime.UtcNow.AddDays(7)
            };

            user.UserId = await _users.CreateAsync(user);

            var accessToken = _token.GenerateToken(user.UserId, user.Email, user.Role);

            var dto = new AuthResponseDto(
                AccessToken: accessToken,
                RefreshToken: user.RefreshToken,
                ExpiresAt: DateTime.UtcNow.AddHours(1),
                User: new UserDto(user.UserId, user.FirstName, user.LastName,
                                  user.Email, user.Role, user.TeamId, user.IsActive)
            );

            return Result<AuthResponseDto>.Success(dto);
        }
    }

    public class LoginCommandHandler : IRequestHandler<LoginCommand, Result<AuthResponseDto>>
    {
        private readonly IUserRepository _users;
        private readonly ITokenService _token;

        public LoginCommandHandler(IUserRepository users, ITokenService token)
        {
            _users = users;
            _token = token;
        }

        public async Task<Result<AuthResponseDto>> Handle(LoginCommand cmd, CancellationToken ct)
        {
            var user = await _users.GetByEmailAsync(cmd.Email);
            if (user is null)
                return Result<AuthResponseDto>.Failure("Invalid email or password.");

            if (!BCrypt.Net.BCrypt.Verify(cmd.Password, user.PasswordHash))
                return Result<AuthResponseDto>.Failure("Invalid email or password.");

            var newAccessToken = _token.GenerateToken(user.UserId, user.Email, user.Role);
            var newRefreshToken = _token.GenerateRefreshToken();

            user.RefreshToken = newRefreshToken;
            user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
            await _users.UpdateAsync(user);

            var dto = new AuthResponseDto(
                AccessToken: newAccessToken,
                RefreshToken: newRefreshToken,
                ExpiresAt: DateTime.UtcNow.AddHours(1),
                User: new UserDto(user.UserId, user.FirstName, user.LastName,
                                  user.Email, user.Role, user.TeamId, user.IsActive)
            );

            return Result<AuthResponseDto>.Success(dto);
        }
    }

    public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, Result<AuthResponseDto>>
    {
        private readonly IUserRepository _users;
        private readonly ITokenService _token;

        public RefreshTokenCommandHandler(IUserRepository users, ITokenService token)
        {
            _users = users;
            _token = token;
        }

        public async Task<Result<AuthResponseDto>> Handle(RefreshTokenCommand cmd, CancellationToken ct)
        {
            // Validate the expired access token and extract claims
            ClaimsPrincipal principal;
            try
            {
                principal = _token.GetPrincipal(cmd.AccessToken);
            }
            catch
            {
                return Result<AuthResponseDto>.Failure("Invalid access token.");
            }

            var userIdStr = principal.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
            if (!int.TryParse(userIdStr, out var userId))
                return Result<AuthResponseDto>.Failure("Invalid token claims.");

            var user = await _users.GetByIdAsync(userId);
            if (user is null)
                return Result<AuthResponseDto>.Failure("User not found.");

            if (user.RefreshToken != cmd.RefreshToken)
                return Result<AuthResponseDto>.Failure("Refresh token does not match.");

            if (user.RefreshTokenExpiry < DateTime.UtcNow)
                return Result<AuthResponseDto>.Failure("Refresh token has expired. Please log in again.");

            // Issue new tokens
            var newAccessToken = _token.GenerateToken(user.UserId, user.Email, user.Role);
            var newRefreshToken = _token.GenerateRefreshToken();

            user.RefreshToken = newRefreshToken;
            user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
            await _users.UpdateAsync(user);

            var dto = new AuthResponseDto(
                AccessToken: newAccessToken,
                RefreshToken: newRefreshToken,
                ExpiresAt: DateTime.UtcNow.AddHours(1),
                User: new UserDto(user.UserId, user.FirstName, user.LastName,
                                  user.Email, user.Role, user.TeamId, user.IsActive)
            );

            return Result<AuthResponseDto>.Success(dto);
        }
    }
}