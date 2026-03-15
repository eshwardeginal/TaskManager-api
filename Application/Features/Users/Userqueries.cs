using Application.Common.Models;
using Application.DTOs;
using Domain.Interfaces;
using MediatR;

namespace Application.Features.Users.Queries
{
    // ── Get All Users ────────────────────────────────────────────────────────

    public record GetUsersQuery() : IRequest<IEnumerable<UserDto>>;

    public class GetUsersQueryHandler : IRequestHandler<GetUsersQuery, IEnumerable<UserDto>>
    {
        private readonly IUserRepository _users;

        public GetUsersQueryHandler(IUserRepository users) => _users = users;

        public async Task<IEnumerable<UserDto>> Handle(GetUsersQuery q, CancellationToken ct)
        {
            var users = await _users.GetAllAsync();
            return users.Select(u => new UserDto(
                u.UserId, u.FirstName, u.LastName,
                u.Email, u.Role, u.TeamId, u.IsActive));
        }
    }

    // ── Get User By Id ───────────────────────────────────────────────────────

    public record GetUserByIdQuery(int UserId) : IRequest<Result<UserDto>>;

    public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, Result<UserDto>>
    {
        private readonly IUserRepository _users;

        public GetUserByIdQueryHandler(IUserRepository users) => _users = users;

        public async Task<Result<UserDto>> Handle(GetUserByIdQuery q, CancellationToken ct)
        {
            var user = await _users.GetByIdAsync(q.UserId);
            if (user is null)
                return Result<UserDto>.Failure("User not found.");

            return Result<UserDto>.Success(new UserDto(
                user.UserId, user.FirstName, user.LastName,
                user.Email, user.Role, user.TeamId, user.IsActive));
        }
    }
}