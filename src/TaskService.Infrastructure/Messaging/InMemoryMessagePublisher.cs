using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace TaskService.Infrastructure.Messaging;

public class InMemoryMessagePublisher : IMessagePublisher
{
    private readonly ILogger<InMemoryMessagePublisher> _logger;

    public InMemoryMessagePublisher(ILogger<InMemoryMessagePublisher> logger)
    {
        _logger = logger;
    }

    public Task PublishAsync<T>(T message, CancellationToken cancellationToken = default) where T : class
    {
        _logger.LogInformation("Message published (In-Memory): {MessageType} - {Message}", 
            typeof(T).Name, 
            System.Text.Json.JsonSerializer.Serialize(message));
        
        return Task.CompletedTask;
    }
}
