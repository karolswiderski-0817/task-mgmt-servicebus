using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TaskService.Domain.Entities;
using TaskService.Infrastructure.Data;

namespace TaskService.Infrastructure.Repositories;

public class EfTaskRepository(AppDbContext db) : ITaskRepository
{
    public async Task<TaskItem> AddAsync(TaskItem task, CancellationToken ct = default)
    {
        db.Tasks.Add(task);
        await db.SaveChangesAsync(ct);
        return task;
    }
    public Task<TaskItem?> GetByIdAsync(int id, CancellationToken ct = default) => db.Tasks.FirstOrDefaultAsync(t => t.Id == id, ct);
    public Task<List<TaskItem>> ListAsync(CancellationToken ct = default) => db.Tasks.ToListAsync(ct);
    public Task SaveChangesAsync(CancellationToken ct = default) => db.SaveChangesAsync(ct);
}
