using Application.Common.Models;
using Application.DTOs;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Services;
using FluentValidation;
using MediatR;
using System.Linq;

namespace Application.Features.Projects.Commands
{
    // ── Create Project ───────────────────────────────────────────────────────

    public record CreateProjectCommand(
        string ProjectName,
        string? Description,
        DateTime StartDate,
        DateTime? EndDate
    ) : IRequest<Result<int>>;

    public class CreateProjectCommandValidator : AbstractValidator<CreateProjectCommand>
    {
        public CreateProjectCommandValidator()
        {
            RuleFor(x => x.ProjectName).NotEmpty().MaximumLength(200);
            RuleFor(x => x.StartDate).NotEmpty();
            RuleFor(x => x.EndDate).GreaterThan(x => x.StartDate).When(x => x.EndDate.HasValue);
        }
    }

    public class CreateProjectCommandHandler : IRequestHandler<CreateProjectCommand, Result<int>>
    {
        private readonly IProjectRepository _projects;
        private readonly ICurrentUserService _currentUser;

        public CreateProjectCommandHandler(IProjectRepository projects, ICurrentUserService currentUser)
        {
            _projects = projects;
            _currentUser = currentUser;
        }

        public async Task<Result<int>> Handle(CreateProjectCommand cmd, CancellationToken ct)
        {
            var project = new Project
            {
                ProjectName = cmd.ProjectName,
                Description = cmd.Description,
                StartDate = cmd.StartDate,
                EndDate = cmd.EndDate,
                Status = Domain.Enums.PTaskStatus.Todo,
                CreatedBy = _currentUser.UserId
            };

            var id = await _projects.CreateAsync(project);
            return Result<int>.Success(id);
        }
    }

    // ── Update Project ───────────────────────────────────────────────────────

    public record UpdateProjectCommand(
        int ProjectId,
        string ProjectName,
        string? Description,
        DateTime StartDate,
        DateTime? EndDate,
        Domain.Enums.PTaskStatus Status
    ) : IRequest<Result>;

    public class UpdateProjectCommandValidator : AbstractValidator<UpdateProjectCommand>
    {
        public UpdateProjectCommandValidator()
        {
            RuleFor(x => x.ProjectId).GreaterThan(0);
            RuleFor(x => x.ProjectName).NotEmpty().MaximumLength(200);
        }
    }

    public class UpdateProjectCommandHandler : IRequestHandler<UpdateProjectCommand, Result>
    {
        private readonly IProjectRepository _projects;

        public UpdateProjectCommandHandler(IProjectRepository projects) => _projects = projects;

        public async Task<Result> Handle(UpdateProjectCommand cmd, CancellationToken ct)
        {
            var project = await _projects.GetByIdAsync(cmd.ProjectId);
            if (project is null) return Result.Failure("Project not found.");

            project.ProjectName = cmd.ProjectName;
            project.Description = cmd.Description;
            project.StartDate = cmd.StartDate;
            project.EndDate = cmd.EndDate;
            project.Status = cmd.Status;

            await _projects.UpdateAsync(project);
            return Result.Success();
        }
    }
}

namespace Application.Features.Projects.Queries
{
    // ── Get All Projects ─────────────────────────────────────────────────────

    public record GetProjectsQuery() : IRequest<IEnumerable<ProjectDto>>;

    public class GetProjectsQueryHandler : IRequestHandler<GetProjectsQuery, IEnumerable<ProjectDto>>
    {
        private readonly IProjectRepository _projects;

        public GetProjectsQueryHandler(IProjectRepository projects) => _projects = projects;

        public async Task<IEnumerable<ProjectDto>> Handle(GetProjectsQuery q, CancellationToken ct)
        {
            var projects = await _projects.GetAllAsync();
            return projects.Select(p => new ProjectDto(
                p.ProjectId, p.ProjectName, p.Description,
                p.StartDate, p.EndDate, p.Status, p.CreatedBy));
        }
    }

    // ── Get Project By Id ────────────────────────────────────────────────────

    public record GetProjectByIdQuery(int ProjectId) : IRequest<Result<ProjectDto>>;

    public class GetProjectByIdQueryHandler : IRequestHandler<GetProjectByIdQuery, Result<ProjectDto>>
    {
        private readonly IProjectRepository _projects;

        public GetProjectByIdQueryHandler(IProjectRepository projects) => _projects = projects;

        public async Task<Result<ProjectDto>> Handle(GetProjectByIdQuery q, CancellationToken ct)
        {
            var p = await _projects.GetByIdAsync(q.ProjectId);
            if (p is null) return Result<ProjectDto>.Failure("Project not found.");

            var dto = new ProjectDto(p.ProjectId, p.ProjectName, p.Description,
                                     p.StartDate, p.EndDate, p.Status, p.CreatedBy);
            return Result<ProjectDto>.Success(dto);
        }
    }
}