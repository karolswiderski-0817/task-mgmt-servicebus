using System.Collections.Generic;
using MediatR;
using TaskService.Domain.Entities;

namespace TaskService.Application.Commands;

public record GetTasksQuery : IRequest<List<TaskItem>>;
