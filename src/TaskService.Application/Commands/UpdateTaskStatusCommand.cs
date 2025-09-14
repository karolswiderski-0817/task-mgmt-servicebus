using MediatR;
using TaskService.Domain.Entities;

namespace TaskService.Application.Commands;

public record UpdateTaskStatusCommand(int TaskId, TaskStatus NewStatus) : IRequest<UpdateTaskStatusResult>;
