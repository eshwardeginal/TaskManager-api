using Dapper;
using Domain.Entities;
using Domain.Interfaces;
using Infrastructures.Persistence;

namespace Infrastructures.Persistence
{
    public class CommentRepository : ICommentRepository
    {
        private readonly DapperContext _ctx;

        public CommentRepository(DapperContext ctx) => _ctx = ctx;

        public async Task<IEnumerable<Comment>> GetByTaskIdAsync(int taskId)
        {
            const string sql = """
                SELECT c.CommentId, c.TaskId, c.UserId, c.CommentText, c.CreatedAt,
                       u.UserId, u.FirstName, u.LastName
                FROM   Comments c
                INNER JOIN Users u ON u.UserId = c.UserId
                WHERE  c.TaskId = @TaskId
                ORDER  BY c.CreatedAt ASC
                """;

            using var conn = _ctx.CreateConnection();
            return await conn.QueryAsync<Comment, User, Comment>(
                sql,
                (comment, user) => { comment.User = user; return comment; },
                new { TaskId = taskId },
                splitOn: "UserId");
        }

        public async Task<int> CreateAsync(Comment comment)
        {
            const string sql = """
                INSERT INTO Comments
                    (TaskId, UserId, CommentText, CreatedAt)
                OUTPUT INSERTED.CommentId
                VALUES
                    (@TaskId, @UserId, @CommentText, @CreatedAt)
                """;

            using var conn = _ctx.CreateConnection();
            return await conn.ExecuteScalarAsync<int>(sql, comment);
        }

        public async Task DeleteAsync(int commentId)
        {
            const string sql = "DELETE FROM Comments WHERE CommentId = @CommentId";

            using var conn = _ctx.CreateConnection();
            await conn.ExecuteAsync(sql, new { CommentId = commentId });
        }
    }
}