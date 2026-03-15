using Domain.Enums;
using System.Security.Claims;

namespace Domain.Services
{
    public interface ICurrentUserService
    {
        int UserId { get; }
        string Email { get; }
        UserRole Role { get; }
        bool IsAuthenticated { get; }
    }

    public interface ITokenService
    {
        string GenerateToken(int userId, string email, UserRole role);
        string GenerateRefreshToken();
        ClaimsPrincipal GetPrincipal(string token);
    }
}