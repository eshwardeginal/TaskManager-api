using Application.Common.Models;
using Application.DTOs;
using Domain.Enums;
using Domain.Interfaces;
using MediatR;

namespace Application.Features.Tasks.Queries
{
    // ── Get Tasks (Paged + Filtered) ─────────────────────────────────────────

    public record GetTasksQuery(
        int Page = 1,
        int PageSize = 20,
        int? ProjectId = null,
        Domain.Enums.PTaskStatus? Status = null,
        Priority? Priority = null,
        int? AssignedTo = null,
        string? Search = null
    ) : IRequest<PagedResult<TaskDto>>;

    public class GetTasksQueryHandler : IRequestHandler<GetTasksQuery, PagedResult<TaskDto>>
    {
        private readonly ITaskRepository _tasks;

        public GetTasksQueryHandler(ITaskRepository tasks) => _tasks = tasks;

        public async Task<PagedResult<TaskDto>> Handle(GetTasksQuery q, CancellationToken ct)
        {
            var (items, total) = await _tasks.GetPagedAsync(
                q.Page, q.PageSize, q.ProjectId, q.Status, q.Priority, q.AssignedTo, q.Search);

            var dtos = items.Select(t => new TaskDto(
                t.TaskId, t.Title, t.Description, t.Status, t.Priority,
                t.DueDate, t.ProjectId, t.AssignedTo,
                t.AssignedUser is null ? null : $"{t.AssignedUser.FirstName} {t.AssignedUser.LastName}",
                t.CreatedBy, t.CreatedAt, t.UpdatedAt));

            return PagedResult<TaskDto>.Create(dtos, total, q.Page, q.PageSize);
        }
    }

    // ── Get Task By Id ───────────────────────────────────────────────────────

    public record GetTaskByIdQuery(int TaskId) : IRequest<Result<TaskDto>>;

    public class GetTaskByIdQueryHandler : IRequestHandler<GetTaskByIdQuery, Result<TaskDto>>
    {
        private readonly ITaskRepository _tasks;

        public GetTaskByIdQueryHandler(ITaskRepository tasks) => _tasks = tasks;

        public async Task<Result<TaskDto>> Handle(GetTaskByIdQuery q, CancellationToken ct)
        {
            var task = await _tasks.GetByIdAsync(q.TaskId);
            if (task is null) return Result<TaskDto>.Failure("Task not found.");

            var dto = new TaskDto(
                task.TaskId, task.Title, task.Description, task.Status, task.Priority,
                task.DueDate, task.ProjectId, task.AssignedTo,
                task.AssignedUser is null ? null : $"{task.AssignedUser.FirstName} {task.AssignedUser.LastName}",
                task.CreatedBy, task.CreatedAt, task.UpdatedAt);

            return Result<TaskDto>.Success(dto);
        }
    }

    // ── Get Task History ─────────────────────────────────────────────────────

    public record GetTaskHistoryQuery(int TaskId) : IRequest<Result<IEnumerable<TaskHistoryDto>>>;

    public class GetTaskHistoryQueryHandler : IRequestHandler<GetTaskHistoryQuery, Result<IEnumerable<TaskHistoryDto>>>
    {
        private readonly ITaskRepository _tasks;

        public GetTaskHistoryQueryHandler(ITaskRepository tasks) => _tasks = tasks;

        public async Task<Result<IEnumerable<TaskHistoryDto>>> Handle(GetTaskHistoryQuery q, CancellationToken ct)
        {
            var history = await _tasks.GetHistoryAsync(q.TaskId);

            var dtos = history.Select(h => new TaskHistoryDto(
                h.HistoryId, h.TaskId, h.FieldName, h.OldValue, h.NewValue,
                h.ChangedBy,
                h.ChangedByUser is null ? "Unknown" : $"{h.ChangedByUser.FirstName} {h.ChangedByUser.LastName}",
                h.ChangedAt));

            return Result<IEnumerable<TaskHistoryDto>>.Success(dtos);
        }
    }
}