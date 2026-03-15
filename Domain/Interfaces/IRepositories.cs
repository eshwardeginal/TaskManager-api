using Domain.Entities;

namespace Domain.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(int userId);
        Task<User?> GetByEmailAsync(string email);
        Task<IEnumerable<User>> GetAllAsync();
        Task<int> CreateAsync(User user);
        Task UpdateAsync(User user);
        Task<bool> ExistsAsync(string email);
    }

    public interface IProjectRepository
    {
        Task<Project?> GetByIdAsync(int projectId);
        Task<IEnumerable<Project>> GetAllAsync();
        Task<IEnumerable<Project>> GetByCreatorAsync(int userId);
        Task<int> CreateAsync(Project project);
        Task UpdateAsync(Project project);
        Task DeleteAsync(int projectId);
    }

    public interface ITaskRepository
    {
        Task<TaskItem?> GetByIdAsync(int taskId);
        Task<(IEnumerable<TaskItem> Items, int TotalCount)> GetPagedAsync(
            int page, int pageSize,
            int? projectId = null,
            Domain.Enums.PTaskStatus? status = null,
            Domain.Enums.Priority? priority = null,
            int? assignedTo = null,
            string? search = null);
        Task<int> CreateAsync(TaskItem task);
        Task UpdateAsync(TaskItem task);
        Task DeleteAsync(int taskId);
        Task<IEnumerable<TaskHistory>> GetHistoryAsync(int taskId);
        Task AddHistoryAsync(TaskHistory history);
    }

    public interface ICommentRepository
    {
        Task<IEnumerable<Comment>> GetByTaskIdAsync(int taskId);
        Task<int> CreateAsync(Comment comment);
        Task DeleteAsync(int commentId);
    }
}