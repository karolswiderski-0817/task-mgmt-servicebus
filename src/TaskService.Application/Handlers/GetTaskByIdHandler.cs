using System.Threading;
using System.Threading.Tasks;
using MediatR;
using TaskService.Domain.Entities;
using TaskService.Infrastructure.Repositories;
using TaskService.Application.Commands;

namespace TaskService.Application.Handlers;

public class GetTaskByIdHandler : IRequestHandler<GetTaskByIdQuery, TaskItem?>
{
    private readonly ITaskRepository _repository;

    public GetTaskByIdHandler(ITaskRepository repository)
    {
        _repository = repository;
    }

    public async Task<TaskItem?> Handle(GetTaskByIdQuery request, CancellationToken cancellationToken)
    {
        return await _repository.GetByIdAsync(request.Id, cancellationToken);
    }
}
