using System.ComponentModel.DataAnnotations;

namespace TaskService.Domain.Entities;

public class TaskItem
{
    public int Id { get; set; }
    [Required, MaxLength(200)] public string Name { get; set; } = string.Empty;
    [MaxLength(2000)] public string? Description { get; set; }
    public TaskStatus Status { get; private set; } = TaskStatus.NotStarted;
    public DateTime CreatedAtUtc { get; private set; } = DateTime.UtcNow;
    public DateTime? CompletedAtUtc { get; private set; }
    public bool TryUpdateStatus(TaskStatus newStatus, out string? error)
    {
        error = null;
        bool valid = Status switch
        {
            TaskStatus.NotStarted => newStatus == TaskStatus.InProgress,
            TaskStatus.InProgress => newStatus == TaskStatus.Completed,
            TaskStatus.Completed => false,
            _ => false
        };
        if (!valid)
        {
            error = $"Invalid transition from {Status} to {newStatus}";
            return false;
        }
        Status = newStatus;
        if (Status == TaskStatus.Completed) CompletedAtUtc = DateTime.UtcNow;
        return true;
    }
}
