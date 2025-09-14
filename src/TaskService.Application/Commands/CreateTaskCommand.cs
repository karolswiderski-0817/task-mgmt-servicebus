using MediatR;
using TaskService.Domain.Entities;

public record CreateTaskCommand(string Name, string? Description) : IRequest<TaskItem>;
