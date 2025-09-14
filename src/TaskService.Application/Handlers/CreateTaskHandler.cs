using System.Threading;
using System.Threading.Tasks;
using MediatR;
using TaskService.Domain.Entities;
using TaskService.Infrastructure.Repositories;

public class CreateTaskHandler : IRequestHandler<CreateTaskCommand, TaskItem>
{
    private readonly ITaskRepository _repo;

    public CreateTaskHandler(ITaskRepository repo) => _repo = repo;

    public async Task<TaskItem> Handle(CreateTaskCommand request, CancellationToken ct)
    {
        var task = new TaskItem { Name = request.Name, Description = request.Description };
        await _repo.AddAsync(task, ct);
        return task;
    }
}
