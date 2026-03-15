using Application.Features.Tasks.Commands;
using Application.Features.Tasks.Queries;
using Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TaskManager.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TasksController : ControllerBase
    {
        private readonly IMediator _mediator;

        public TasksController(IMediator mediator) => _mediator = mediator;

        /// <summary>Get paged + filtered list of tasks — all authenticated users</summary>
        [HttpGet]
        public async Task<IActionResult> GetTasks(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] int? projectId = null,
            [FromQuery] Domain.Enums.PTaskStatus? status = null,
            [FromQuery] Priority? priority = null,
            [FromQuery] int? assignedTo = null,
            [FromQuery] string? search = null)
        {
            var result = await _mediator.Send(
                new GetTasksQuery(page, pageSize, projectId, status, priority, assignedTo, search));
            return Ok(result);
        }

        /// <summary>Get a single task — all authenticated users</summary>
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _mediator.Send(new GetTaskByIdQuery(id));
            return result.IsSuccess
                ? Ok(result.Value)
                : NotFound(new { error = result.Error });
        }

        /// <summary>Get task audit history — all authenticated users</summary>
        [HttpGet("{id:int}/history")]
        public async Task<IActionResult> GetHistory(int id)
        {
            var result = await _mediator.Send(new GetTaskHistoryQuery(id));
            return result.IsSuccess
                ? Ok(result.Value)
                : NotFound(new { error = result.Error });
        }

        /// <summary>Create a task — Admin and Manager only</summary>
        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Create([FromBody] CreateTaskCommand command)
        {
            var result = await _mediator.Send(command);
            return result.IsSuccess
                ? CreatedAtAction(nameof(GetById), new { id = result.Value }, new { taskId = result.Value })
                : BadRequest(new { error = result.Error });
        }

        /// <summary>Update task status — all authenticated users (own tasks)</summary>
        [HttpPatch("{id:int}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateStatusRequest request)
        {
            var result = await _mediator.Send(new UpdateTaskStatusCommand(id, request.NewStatus));
            return result.IsSuccess
                ? NoContent()
                : BadRequest(new { error = result.Error });
        }

        /// <summary>Assign a task — Admin and Manager only</summary>
        [HttpPatch("{id:int}/assign")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Assign(int id, [FromBody] AssignRequest request)
        {
            var result = await _mediator.Send(new AssignTaskCommand(id, request.AssignedTo));
            return result.IsSuccess
                ? NoContent()
                : BadRequest(new { error = result.Error });
        }

        /// <summary>Delete a task — Admin only</summary>
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _mediator.Send(new DeleteTaskCommand(id));
            return result.IsSuccess
                ? NoContent()
                : NotFound(new { error = result.Error });
        }
    }

    public record UpdateStatusRequest(Domain.Enums.PTaskStatus NewStatus);
    public record AssignRequest(int AssignedTo);
}