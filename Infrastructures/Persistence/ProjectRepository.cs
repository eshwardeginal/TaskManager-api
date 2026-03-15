using Dapper;
using Domain.Entities;
using Domain.Interfaces;
using Infrastructures.Persistence;

namespace Infrastructures.Persistence
{
    public class ProjectRepository : IProjectRepository
    {
        private readonly DapperContext _ctx;

        public ProjectRepository(DapperContext ctx) => _ctx = ctx;

        public async Task<Project?> GetByIdAsync(int projectId)
        {
            const string sql = """
                SELECT ProjectId, ProjectName, Description,
                       StartDate, EndDate, Status, CreatedBy
                FROM   Projects
                WHERE  ProjectId = @ProjectId
                """;

            using var conn = _ctx.CreateConnection();
            return await conn.QueryFirstOrDefaultAsync<Project>(sql, new { ProjectId = projectId });
        }

        public async Task<IEnumerable<Project>> GetAllAsync()
        {
            const string sql = """
                SELECT ProjectId, ProjectName, Description,
                       StartDate, EndDate, Status, CreatedBy
                FROM   Projects
                ORDER  BY StartDate DESC
                """;

            using var conn = _ctx.CreateConnection();
            return await conn.QueryAsync<Project>(sql);
        }

        public async Task<IEnumerable<Project>> GetByCreatorAsync(int userId)
        {
            const string sql = """
                SELECT ProjectId, ProjectName, Description,
                       StartDate, EndDate, Status, CreatedBy
                FROM   Projects
                WHERE  CreatedBy = @UserId
                ORDER  BY StartDate DESC
                """;

            using var conn = _ctx.CreateConnection();
            return await conn.QueryAsync<Project>(sql, new { UserId = userId });
        }

        public async Task<int> CreateAsync(Project project)
        {
            const string sql = """
                INSERT INTO Projects
                    (ProjectName, Description, StartDate, EndDate, Status, CreatedBy)
                OUTPUT INSERTED.ProjectId
                VALUES
                    (@ProjectName, @Description, @StartDate, @EndDate, @Status, @CreatedBy)
                """;

            using var conn = _ctx.CreateConnection();
            return await conn.ExecuteScalarAsync<int>(sql, project);
        }

        public async Task UpdateAsync(Project project)
        {
            const string sql = """
                UPDATE Projects SET
                    ProjectName = @ProjectName,
                    Description = @Description,
                    StartDate   = @StartDate,
                    EndDate     = @EndDate,
                    Status      = @Status
                WHERE ProjectId = @ProjectId
                """;

            using var conn = _ctx.CreateConnection();
            await conn.ExecuteAsync(sql, project);
        }

        public async Task DeleteAsync(int projectId)
        {
            const string sql = "DELETE FROM Projects WHERE ProjectId = @ProjectId";

            using var conn = _ctx.CreateConnection();
            await conn.ExecuteAsync(sql, new { ProjectId = projectId });
        }
    }
}