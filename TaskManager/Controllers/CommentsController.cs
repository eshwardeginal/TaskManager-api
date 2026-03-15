using Application.Features.Comments.Commands;
using Application.Features.Comments.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TaskManager.Controllers
{
    [Route("api/tasks/{taskId:int}/[controller]")]
    [ApiController]
    [Authorize]
    public class CommentsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CommentsController(IMediator mediator) => _mediator = mediator;

        /// <summary>Get all comments for a task</summary>
        [HttpGet]
        public async Task<IActionResult> GetByTask(int taskId)
        {
            var result = await _mediator.Send(new GetCommentsByTaskQuery(taskId));
            return Ok(result);
        }

        /// <summary>Add a comment to a task</summary>
        [HttpPost]
        public async Task<IActionResult> Add(int taskId, [FromBody] AddCommentRequest request)
        {
            var result = await _mediator.Send(new AddCommentCommand(taskId, request.CommentText));
            return result.IsSuccess
                ? Ok(new { commentId = result.Value })
                : BadRequest(new { error = result.Error });
        }
    }

    public record AddCommentRequest(string CommentText);
}