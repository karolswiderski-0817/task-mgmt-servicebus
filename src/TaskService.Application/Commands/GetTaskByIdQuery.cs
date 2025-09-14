using MediatR;
using TaskService.Domain.Entities;

namespace TaskService.Application.Commands;

public record GetTaskByIdQuery(int Id) : IRequest<TaskItem?>;
