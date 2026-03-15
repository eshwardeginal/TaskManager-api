using Application.Common.Models;
using Domain.Enums;
using Domain.Exceptions;
using Domain.Interfaces;
using Domain.Services;
using FluentValidation;
using MediatR;

namespace Application.Features.Users.Commands
{
    // ── Update Role ──────────────────────────────────────────────────────────

    public record UpdateUserRoleCommand(
        int UserId,
        UserRole NewRole
    ) : IRequest<Result>;

    public class UpdateUserRoleCommandValidator : AbstractValidator<UpdateUserRoleCommand>
    {
        public UpdateUserRoleCommandValidator()
        {
            RuleFor(x => x.UserId).GreaterThan(0);
            RuleFor(x => x.NewRole).IsInEnum();
        }
    }

    public class UpdateUserRoleCommandHandler : IRequestHandler<UpdateUserRoleCommand, Result>
    {
        private readonly IUserRepository _users;
        private readonly ICurrentUserService _currentUser;

        public UpdateUserRoleCommandHandler(IUserRepository users, ICurrentUserService currentUser)
        {
            _users = users;
            _currentUser = currentUser;
        }

        public async Task<Result> Handle(UpdateUserRoleCommand cmd, CancellationToken ct)
        {
            // Prevent admins from demoting themselves
            if (cmd.UserId == _currentUser.UserId)
                throw new DomainException("You cannot change your own role.");

            var user = await _users.GetByIdAsync(cmd.UserId);
            if (user is null)
                return Result.Failure("User not found.");

            user.Role = cmd.NewRole;
            await _users.UpdateAsync(user);

            return Result.Success();
        }
    }

    // ── Deactivate User ──────────────────────────────────────────────────────

    public record DeactivateUserCommand(int UserId) : IRequest<Result>;

    public class DeactivateUserCommandValidator : AbstractValidator<DeactivateUserCommand>
    {
        public DeactivateUserCommandValidator()
        {
            RuleFor(x => x.UserId).GreaterThan(0);
        }
    }

    public class DeactivateUserCommandHandler : IRequestHandler<DeactivateUserCommand, Result>
    {
        private readonly IUserRepository _users;
        private readonly ICurrentUserService _currentUser;

        public DeactivateUserCommandHandler(IUserRepository users, ICurrentUserService currentUser)
        {
            _users = users;
            _currentUser = currentUser;
        }

        public async Task<Result> Handle(DeactivateUserCommand cmd, CancellationToken ct)
        {
            if (cmd.UserId == _currentUser.UserId)
                throw new DomainException("You cannot deactivate your own account.");

            var user = await _users.GetByIdAsync(cmd.UserId);
            if (user is null)
                return Result.Failure("User not found.");

            if (!user.IsActive)
                return Result.Failure("User is already deactivated.");

            user.IsActive = false;
            user.RefreshToken = null;       // invalidate any active sessions
            user.RefreshTokenExpiry = null;
            await _users.UpdateAsync(user);

            return Result.Success();
        }
    }

    // ── Reactivate User ──────────────────────────────────────────────────────

    public record ReactivateUserCommand(int UserId) : IRequest<Result>;

    public class ReactivateUserCommandHandler : IRequestHandler<ReactivateUserCommand, Result>
    {
        private readonly IUserRepository _users;

        public ReactivateUserCommandHandler(IUserRepository users) => _users = users;

        public async Task<Result> Handle(ReactivateUserCommand cmd, CancellationToken ct)
        {
            var user = await _users.GetByIdAsync(cmd.UserId);
            if (user is null)
                return Result.Failure("User not found.");

            if (user.IsActive)
                return Result.Failure("User is already active.");

            user.IsActive = true;
            await _users.UpdateAsync(user);

            return Result.Success();
        }
    }
}