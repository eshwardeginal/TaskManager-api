using Application.Features.Projects.Commands;
using Application.Features.Projects.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TaskManager.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProjectsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ProjectsController(IMediator mediator) => _mediator = mediator;

        /// <summary>Get all projects — all authenticated users</summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new GetProjectsQuery());
            return Ok(result);
        }

        /// <summary>Get project by ID — all authenticated users</summary>
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _mediator.Send(new GetProjectByIdQuery(id));
            return result.IsSuccess
                ? Ok(result.Value)
                : NotFound(new { error = result.Error });
        }

        /// <summary>Create a project — Admin and Manager only</summary>
        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Create([FromBody] CreateProjectCommand command)
        {
            var result = await _mediator.Send(command);
            return result.IsSuccess
                ? CreatedAtAction(nameof(GetById), new { id = result.Value }, new { projectId = result.Value })
                : BadRequest(new { error = result.Error });
        }

        /// <summary>Update a project — Admin and Manager only</summary>
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateProjectCommand command)
        {
            if (id != command.ProjectId)
                return BadRequest(new { error = "Route ID does not match body ProjectId." });

            var result = await _mediator.Send(command);
            return result.IsSuccess
                ? NoContent()
                : NotFound(new { error = result.Error });
        }
    }
}