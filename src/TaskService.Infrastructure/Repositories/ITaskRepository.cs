using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TaskService.Domain.Entities;

namespace TaskService.Infrastructure.Repositories;

public interface ITaskRepository
{
    Task<TaskItem> AddAsync(TaskItem task, CancellationToken ct = default);
    Task<TaskItem?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<List<TaskItem>> ListAsync(CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}
