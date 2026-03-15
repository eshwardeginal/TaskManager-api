using Application.Common.Models;
using Application.DTOs;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Services;
using FluentValidation;
using MediatR;

namespace Application.Features.Comments.Commands
{
    public record AddCommentCommand(int TaskId, string CommentText) : IRequest<Result<int>>;

    public class AddCommentCommandValidator : AbstractValidator<AddCommentCommand>
    {
        public AddCommentCommandValidator()
        {
            RuleFor(x => x.TaskId).GreaterThan(0);
            RuleFor(x => x.CommentText).NotEmpty().MaximumLength(2000);
        }
    }

    public class AddCommentCommandHandler : IRequestHandler<AddCommentCommand, Result<int>>
    {
        private readonly ICommentRepository _comments;
        private readonly ICurrentUserService _currentUser;

        public AddCommentCommandHandler(ICommentRepository comments, ICurrentUserService currentUser)
        {
            _comments = comments;
            _currentUser = currentUser;
        }

        public async Task<Result<int>> Handle(AddCommentCommand cmd, CancellationToken ct)
        {
            var comment = new Comment
            {
                TaskId = cmd.TaskId,
                UserId = _currentUser.UserId,
                CommentText = cmd.CommentText,
                CreatedAt = DateTime.UtcNow
            };

            var id = await _comments.CreateAsync(comment);
            return Result<int>.Success(id);
        }
    }
}

namespace Application.Features.Comments.Queries
{
    public record GetCommentsByTaskQuery(int TaskId) : IRequest<IEnumerable<CommentDto>>;

    public class GetCommentsByTaskQueryHandler : IRequestHandler<GetCommentsByTaskQuery, IEnumerable<CommentDto>>
    {
        private readonly ICommentRepository _comments;

        public GetCommentsByTaskQueryHandler(ICommentRepository comments) => _comments = comments;

        public async Task<IEnumerable<CommentDto>> Handle(GetCommentsByTaskQuery q, CancellationToken ct)
        {
            var comments = await _comments.GetByTaskIdAsync(q.TaskId);
            return comments.Select(c => new CommentDto(
                c.CommentId, c.TaskId, c.UserId,
                c.User is null ? "Unknown" : $"{c.User.FirstName} {c.User.LastName}",
                c.CommentText, c.CreatedAt));
        }
    }
}