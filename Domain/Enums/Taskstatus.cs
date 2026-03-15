namespace Domain.Enums
{
    public enum PTaskStatus
    {
        Todo,
        InProgress,
        InReview,
        Done,
        Cancelled
    }

    public enum Priority
    {
        Low,
        Medium,
        High,
        Critical
    }

    public enum UserRole
    {
        Admin,
        Manager,
        Member
    }
}