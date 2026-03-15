using Dapper;
using Domain.Entities;
using Domain.Interfaces;
using Infrastructures.Persistence;

namespace Infrastructures.Persistence
{
    public class UserRepository : IUserRepository
    {
        private readonly DapperContext _ctx;

        public UserRepository(DapperContext ctx) => _ctx = ctx;

        public async Task<User?> GetByIdAsync(int userId)
        {
            const string sql = """
                SELECT UserId, FirstName, LastName, Email, PasswordHash,
                       Role, TeamId, IsActive, RefreshToken, RefreshTokenExpiry
                FROM   Users
                WHERE  UserId = @UserId
                """;

            using var conn = _ctx.CreateConnection();
            return await conn.QueryFirstOrDefaultAsync<User>(sql, new { UserId = userId });
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            const string sql = """
                SELECT UserId, FirstName, LastName, Email, PasswordHash,
                       Role, TeamId, IsActive, RefreshToken, RefreshTokenExpiry
                FROM   Users
                WHERE  Email = @Email
                """;

            using var conn = _ctx.CreateConnection();
            return await conn.QueryFirstOrDefaultAsync<User>(sql, new { Email = email });
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            const string sql = """
                SELECT UserId, FirstName, LastName, Email,
                       Role, TeamId, IsActive
                FROM   Users
                ORDER  BY LastName, FirstName
                """;

            using var conn = _ctx.CreateConnection();
            return await conn.QueryAsync<User>(sql);
        }

        public async Task<int> CreateAsync(User user)
        {
            const string sql = """
                INSERT INTO Users
                    (FirstName, LastName, Email, PasswordHash, Role,
                     TeamId, IsActive, RefreshToken, RefreshTokenExpiry)
                OUTPUT INSERTED.UserId
                VALUES
                    (@FirstName, @LastName, @Email, @PasswordHash, @Role,
                     @TeamId, @IsActive, @RefreshToken, @RefreshTokenExpiry)
                """;

            using var conn = _ctx.CreateConnection();
            return await conn.ExecuteScalarAsync<int>(sql, user);
        }

        public async Task UpdateAsync(User user)
        {
            const string sql = """
                UPDATE Users SET
                    FirstName          = @FirstName,
                    LastName           = @LastName,
                    Email              = @Email,
                    PasswordHash       = @PasswordHash,
                    Role               = @Role,
                    TeamId             = @TeamId,
                    IsActive           = @IsActive,
                    RefreshToken       = @RefreshToken,
                    RefreshTokenExpiry = @RefreshTokenExpiry
                WHERE UserId = @UserId
                """;

            using var conn = _ctx.CreateConnection();
            await conn.ExecuteAsync(sql, user);
        }

        public async Task<bool> ExistsAsync(string email)
        {
            const string sql = "SELECT COUNT(1) FROM Users WHERE Email = @Email";

            using var conn = _ctx.CreateConnection();
            var count = await conn.ExecuteScalarAsync<int>(sql, new { Email = email });
            return count > 0;
        }
    }
}