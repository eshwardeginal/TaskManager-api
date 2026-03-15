using Domain.Enums;

namespace Application.DTOs
{
    public record UserDto(
        int UserId,
        string FirstName,
        string LastName,
        string Email,
        UserRole Role,
        int? TeamId,
        bool IsActive
    );

    public record ProjectDto(
        int ProjectId,
        string ProjectName,
        string? Description,
        DateTime StartDate,
        DateTime? EndDate,
        PTaskStatus Status,
        int CreatedBy
    );

    public record TaskDto(
        int TaskId,
        string Title,
        string? Description,
        PTaskStatus Status,
        Priority Priority,
        DateTime? DueDate,
        int ProjectId,
        int? AssignedTo,
        string? AssigneeName,
        int CreatedBy,
        DateTime CreatedAt,
        DateTime UpdatedAt
    );

    public record CommentDto(
        int CommentId,
        int TaskId,
        int UserId,
        string UserFullName,
        string CommentText,
        DateTime CreatedAt
    );

    public record TaskHistoryDto(
        int HistoryId,
        int TaskId,
        string FieldName,
        string? OldValue,
        string? NewValue,
        int ChangedBy,
        string ChangedByName,
        DateTime ChangedAt
    );

    public record AuthResponseDto(
        string AccessToken,
        string RefreshToken,
        DateTime ExpiresAt,
        UserDto User
    );
}