namespace TaskService.Application.Commands;

public record UpdateTaskStatusResult(bool Success, string? ErrorMessage, TaskService.Domain.Entities.TaskItem? Task);
