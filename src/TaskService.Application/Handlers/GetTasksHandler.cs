using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using TaskService.Domain.Entities;
using TaskService.Infrastructure.Repositories;
using TaskService.Application.Commands;

namespace TaskService.Application.Handlers;

public class GetTasksHandler : IRequestHandler<GetTasksQuery, List<TaskItem>>
{
    private readonly ITaskRepository _repository;

    public GetTasksHandler(ITaskRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<TaskItem>> Handle(GetTasksQuery request, CancellationToken cancellationToken)
    {
        return await _repository.ListAsync(cancellationToken);
    }
}
