namespace Domain.Entities
{
    public class Comment
    {
        public int CommentId { get; set; }
        public int TaskId { get; set; }
        public int UserId { get; set; }
        public string CommentText { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public TaskItem? Task { get; set; }
        public User? User { get; set; }
    }

    public class TaskHistory
    {
        public int HistoryId { get; set; }
        public int TaskId { get; set; }
        public string FieldName { get; set; } = string.Empty;
        public string? OldValue { get; set; }
        public string? NewValue { get; set; }
        public int ChangedBy { get; set; }
        public DateTime ChangedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public TaskItem? Task { get; set; }
        public User? ChangedByUser { get; set; }
    }
}