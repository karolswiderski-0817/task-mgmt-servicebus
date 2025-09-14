using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using TaskService.Domain.Entities;
using TaskService.Infrastructure.Repositories;
using TaskService.Application.Commands;
using TaskService.Infrastructure.Messaging;

namespace TaskService.Application.Handlers;

public class UpdateTaskStatusHandler : IRequestHandler<UpdateTaskStatusCommand, UpdateTaskStatusResult>
{
    private readonly ITaskRepository _repository;
    private readonly IMessagePublisher _messagePublisher;

    public UpdateTaskStatusHandler(ITaskRepository repository, IMessagePublisher messagePublisher)
    {
        _repository = repository;
        _messagePublisher = messagePublisher;
    }

    public async Task<UpdateTaskStatusResult> Handle(UpdateTaskStatusCommand request, CancellationToken cancellationToken)
    {
        var task = await _repository.GetByIdAsync(request.TaskId, cancellationToken);
        if (task == null)
        {
            return new UpdateTaskStatusResult(false, "Task not found", null);
        }

        if (!task.TryUpdateStatus(request.NewStatus, out var error))
        {
            return new UpdateTaskStatusResult(false, error, null);
        }

        await _repository.SaveChangesAsync(cancellationToken);

        // Publish message when task is completed
        if (request.NewStatus == Domain.Entities.TaskStatus.Completed)
        {
            var message = new TaskCompletedMessage(task.Id, task.Name, task.CompletedAtUtc ?? DateTime.UtcNow);
            await _messagePublisher.PublishAsync(message, cancellationToken);
        }

        return new UpdateTaskStatusResult(true, null, task);
    }
}
