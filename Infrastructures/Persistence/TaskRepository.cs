using Dapper;
using Domain.Entities;
using Domain.Interfaces;
using Infrastructures.Persistence;
using System.Text;

namespace Infrastructures.Persistence
{
    public class TaskRepository : ITaskRepository
    {
        private readonly DapperContext _ctx;

        public TaskRepository(DapperContext ctx) => _ctx = ctx;

        public async Task<TaskItem?> GetByIdAsync(int taskId)
        {
            const string sql = """
                SELECT t.TaskId, t.Title, t.Description, t.Status, t.Priority,
                       t.DueDate, t.ProjectId, t.AssignedTo, t.CreatedBy,
                       t.CreatedAt, t.UpdatedAt,
                       u.UserId, u.FirstName, u.LastName, u.Email
                FROM   Tasks t
                LEFT JOIN Users u ON u.UserId = t.AssignedTo
                WHERE  t.TaskId = @TaskId
                """;

            using var conn = _ctx.CreateConnection();
            var result = await conn.QueryAsync<TaskItem, User, TaskItem>(
                sql,
                (task, user) => { task.AssignedUser = user; return task; },
                new { TaskId = taskId },
                splitOn: "UserId");

            return result.FirstOrDefault();
        }

        public async Task<(IEnumerable<TaskItem> Items, int TotalCount)> GetPagedAsync(
            int page, int pageSize,
            int? projectId = null,
            Domain.Enums.PTaskStatus? status = null,
            Domain.Enums.Priority? priority = null,
            int? assignedTo = null,
            string? search = null)
        {
            var where = new StringBuilder("WHERE 1=1");
            var p = new DynamicParameters();

            if (projectId.HasValue) { where.Append(" AND t.ProjectId  = @ProjectId"); p.Add("ProjectId", projectId); }
            if (status.HasValue) { where.Append(" AND t.Status      = @Status"); p.Add("Status", (int)status); }
            if (priority.HasValue) { where.Append(" AND t.Priority    = @Priority"); p.Add("Priority", (int)priority); }
            if (assignedTo.HasValue) { where.Append(" AND t.AssignedTo  = @AssignedTo"); p.Add("AssignedTo", assignedTo); }
            if (!string.IsNullOrWhiteSpace(search))
            {
                where.Append(" AND (t.Title LIKE @Search OR t.Description LIKE @Search)");
                p.Add("Search", $"%{search}%");
            }

            p.Add("Offset", (page - 1) * pageSize);
            p.Add("PageSize", pageSize);

            var countSql = $"SELECT COUNT(1) FROM Tasks t {where}";
            var selectSql = $"""
                SELECT t.TaskId, t.Title, t.Description, t.Status, t.Priority,
                       t.DueDate, t.ProjectId, t.AssignedTo, t.CreatedBy,
                       t.CreatedAt, t.UpdatedAt,
                       u.UserId, u.FirstName, u.LastName
                FROM   Tasks t
                LEFT JOIN Users u ON u.UserId = t.AssignedTo
                {where}
                ORDER  BY t.CreatedAt DESC
                OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY
                """;

            using var conn = _ctx.CreateConnection();

            var total = await conn.ExecuteScalarAsync<int>(countSql, p);

            var items = await conn.QueryAsync<TaskItem, User, TaskItem>(
                selectSql,
                (task, user) => { task.AssignedUser = user; return task; },
                p,
                splitOn: "UserId");

            return (items, total);
        }

        public async Task<int> CreateAsync(TaskItem task)
        {
            const string sql = """
                INSERT INTO Tasks
                    (Title, Description, Status, Priority, DueDate,
                     ProjectId, AssignedTo, CreatedBy, CreatedAt, UpdatedAt)
                OUTPUT INSERTED.TaskId
                VALUES
                    (@Title, @Description, @Status, @Priority, @DueDate,
                     @ProjectId, @AssignedTo, @CreatedBy, @CreatedAt, @UpdatedAt)
                """;

            using var conn = _ctx.CreateConnection();
            return await conn.ExecuteScalarAsync<int>(sql, task);
        }

        public async Task UpdateAsync(TaskItem task)
        {
            const string sql = """
                UPDATE Tasks SET
                    Title       = @Title,
                    Description = @Description,
                    Status      = @Status,
                    Priority    = @Priority,
                    DueDate     = @DueDate,
                    AssignedTo  = @AssignedTo,
                    UpdatedAt   = @UpdatedAt
                WHERE TaskId = @TaskId
                """;

            using var conn = _ctx.CreateConnection();
            await conn.ExecuteAsync(sql, task);
        }

        public async Task DeleteAsync(int taskId)
        {
            const string sql = "DELETE FROM Tasks WHERE TaskId = @TaskId";

            using var conn = _ctx.CreateConnection();
            await conn.ExecuteAsync(sql, new { TaskId = taskId });
        }

        public async Task<IEnumerable<TaskHistory>> GetHistoryAsync(int taskId)
        {
            const string sql = """
                SELECT h.HistoryId, h.TaskId, h.FieldName, h.OldValue, h.NewValue,
                       h.ChangedBy, h.ChangedAt,
                       u.UserId, u.FirstName, u.LastName
                FROM   TaskHistory h
                LEFT JOIN Users u ON u.UserId = h.ChangedBy
                WHERE  h.TaskId = @TaskId
                ORDER  BY h.ChangedAt DESC
                """;

            using var conn = _ctx.CreateConnection();
            return await conn.QueryAsync<TaskHistory, User, TaskHistory>(
                sql,
                (history, user) => { history.ChangedByUser = user; return history; },
                new { TaskId = taskId },
                splitOn: "UserId");
        }

        public async Task AddHistoryAsync(TaskHistory history)
        {
            const string sql = """
                INSERT INTO TaskHistory
                    (TaskId, FieldName, OldValue, NewValue, ChangedBy, ChangedAt)
                VALUES
                    (@TaskId, @FieldName, @OldValue, @NewValue, @ChangedBy, @ChangedAt)
                """;

            using var conn = _ctx.CreateConnection();
            await conn.ExecuteAsync(sql, history);
        }
    }
}