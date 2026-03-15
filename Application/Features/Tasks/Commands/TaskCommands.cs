using Application.Common.Models;
using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;
using Domain.Services;
using FluentValidation;
using MediatR;

namespace Application.Features.Tasks.Commands
{
    // ── Create Task ─────────────────────────────────────────────────────────

    public record CreateTaskCommand(
        string Title,
        string? Description,
        Priority Priority,
        DateTime? DueDate,
        int ProjectId,
        int? AssignedTo
    ) : IRequest<Result<int>>;

    public class CreateTaskCommandValidator : AbstractValidator<CreateTaskCommand>
    {
        public CreateTaskCommandValidator()
        {
            RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
            RuleFor(x => x.ProjectId).GreaterThan(0);
            RuleFor(x => x.DueDate).GreaterThan(DateTime.UtcNow).When(x => x.DueDate.HasValue);
        }
    }

    public class CreateTaskCommandHandler : IRequestHandler<CreateTaskCommand, Result<int>>
    {
        private readonly ITaskRepository _tasks;
        private readonly ICurrentUserService _currentUser;

        public CreateTaskCommandHandler(ITaskRepository tasks, ICurrentUserService currentUser)
        {
            _tasks = tasks;
            _currentUser = currentUser;
        }

        public async Task<Result<int>> Handle(CreateTaskCommand cmd, CancellationToken ct)
        {
            var task = new TaskItem
            {
                Title = cmd.Title,
                Description = cmd.Description,
                Priority = cmd.Priority,
                Status = PTaskStatus.Todo,
                DueDate = cmd.DueDate,
                ProjectId = cmd.ProjectId,
                AssignedTo = cmd.AssignedTo,
                CreatedBy = _currentUser.UserId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            var id = await _tasks.CreateAsync(task);
            return Result<int>.Success(id);
        }
    }

    // ── Update Status ────────────────────────────────────────────────────────

    public record UpdateTaskStatusCommand(
        int TaskId,
        Domain.Enums.PTaskStatus NewStatus
    ) : IRequest<Result>;

    public class UpdateTaskStatusCommandValidator : AbstractValidator<UpdateTaskStatusCommand>
    {
        public UpdateTaskStatusCommandValidator()
        {
            RuleFor(x => x.TaskId).GreaterThan(0);
        }
    }

    public class UpdateTaskStatusCommandHandler : IRequestHandler<UpdateTaskStatusCommand, Result>
    {
        private readonly ITaskRepository _tasks;
        private readonly ICurrentUserService _currentUser;

        public UpdateTaskStatusCommandHandler(ITaskRepository tasks, ICurrentUserService currentUser)
        {
            _tasks = tasks;
            _currentUser = currentUser;
        }

        public async Task<Result> Handle(UpdateTaskStatusCommand cmd, CancellationToken ct)
        {
            var task = await _tasks.GetByIdAsync(cmd.TaskId);
            if (task is null) return Result.Failure("Task not found.");

            var history = new TaskHistory
            {
                TaskId = cmd.TaskId,
                FieldName = "Status",
                OldValue = task.Status.ToString(),
                NewValue = cmd.NewStatus.ToString(),
                ChangedBy = _currentUser.UserId,
                ChangedAt = DateTime.UtcNow
            };

            task.Status = cmd.NewStatus;
            task.UpdatedAt = DateTime.UtcNow;

            await _tasks.UpdateAsync(task);
            await _tasks.AddHistoryAsync(history);

            return Result.Success();
        }
    }

    // ── Assign Task ──────────────────────────────────────────────────────────

    public record AssignTaskCommand(int TaskId, int AssignedTo) : IRequest<Result>;

    public class AssignTaskCommandValidator : AbstractValidator<AssignTaskCommand>
    {
        public AssignTaskCommandValidator()
        {
            RuleFor(x => x.TaskId).GreaterThan(0);
            RuleFor(x => x.AssignedTo).GreaterThan(0);
        }
    }

    public class AssignTaskCommandHandler : IRequestHandler<AssignTaskCommand, Result>
    {
        private readonly ITaskRepository _tasks;
        private readonly ICurrentUserService _currentUser;

        public AssignTaskCommandHandler(ITaskRepository tasks, ICurrentUserService currentUser)
        {
            _tasks = tasks;
            _currentUser = currentUser;
        }

        public async Task<Result> Handle(AssignTaskCommand cmd, CancellationToken ct)
        {
            var task = await _tasks.GetByIdAsync(cmd.TaskId);
            if (task is null) return Result.Failure("Task not found.");

            var history = new TaskHistory
            {
                TaskId = cmd.TaskId,
                FieldName = "AssignedTo",
                OldValue = task.AssignedTo?.ToString(),
                NewValue = cmd.AssignedTo.ToString(),
                ChangedBy = _currentUser.UserId,
                ChangedAt = DateTime.UtcNow
            };

            task.AssignedTo = cmd.AssignedTo;
            task.UpdatedAt = DateTime.UtcNow;

            await _tasks.UpdateAsync(task);
            await _tasks.AddHistoryAsync(history);

            return Result.Success();
        }
    }

    // ── Delete Task ──────────────────────────────────────────────────────────

    public record DeleteTaskCommand(int TaskId) : IRequest<Result>;

    public class DeleteTaskCommandHandler : IRequestHandler<DeleteTaskCommand, Result>
    {
        private readonly ITaskRepository _tasks;

        public DeleteTaskCommandHandler(ITaskRepository tasks) => _tasks = tasks;

        public async Task<Result> Handle(DeleteTaskCommand cmd, CancellationToken ct)
        {
            var task = await _tasks.GetByIdAsync(cmd.TaskId);
            if (task is null) return Result.Failure("Task not found.");

            await _tasks.DeleteAsync(cmd.TaskId);
            return Result.Success();
        }
    }
}