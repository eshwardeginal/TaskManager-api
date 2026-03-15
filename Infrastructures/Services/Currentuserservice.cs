using Domain.Enums;
using Domain.Services;
using Microsoft.AspNetCore.Http;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Infrastructures.Services
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _http;

        public CurrentUserService(IHttpContextAccessor http) => _http = http;

        private ClaimsPrincipal? User => _http.HttpContext?.User;

        public bool IsAuthenticated =>
            User?.Identity?.IsAuthenticated ?? false;

        public int UserId =>
            int.Parse(User?.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

        public string Email =>
            User?.FindFirst(ClaimTypes.Email)?.Value ?? string.Empty;

        public UserRole Role
        {
            get
            {
                var roleStr = User?.FindFirst(ClaimTypes.Role)?.Value;
                return Enum.TryParse<UserRole>(roleStr, out var role) ? role : UserRole.Member;
            }
        }
    }
}