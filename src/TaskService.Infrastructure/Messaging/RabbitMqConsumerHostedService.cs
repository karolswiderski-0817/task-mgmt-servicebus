using System;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace TaskService.Infrastructure.Messaging;

public class RabbitMqConsumerHostedService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<RabbitMqConsumerHostedService> _logger;
    private readonly IConfiguration _configuration;
    private IConnection? _connection;
    private IModel? _channel;
    private readonly string _exchangeName;
    private readonly string _queueName;

    public RabbitMqConsumerHostedService(
        IServiceProvider serviceProvider,
        ILogger<RabbitMqConsumerHostedService> logger,
        IConfiguration configuration)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
        _configuration = configuration;
        _exchangeName = configuration["RabbitMQ:ExchangeName"] ?? "task-management";
        _queueName = configuration["RabbitMQ:QueueName"] ?? "task-completed-queue";
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await InitializeRabbitMq();
            await StartConsuming(stoppingToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in RabbitMQ consumer service");
        }
    }

    private async Task InitializeRabbitMq()
    {
        var factory = new ConnectionFactory
        {
            HostName = _configuration["RabbitMQ:HostName"] ?? "localhost",
            Port = int.Parse(_configuration["RabbitMQ:Port"] ?? "5672"),
            UserName = _configuration["RabbitMQ:UserName"] ?? "guest",
            Password = _configuration["RabbitMQ:Password"] ?? "guest"
        };

        _connection = factory.CreateConnection();
        _channel = _connection.CreateModel();

        // Declare exchange
        _channel.ExchangeDeclare(_exchangeName, ExchangeType.Topic, durable: true);

        // Declare queue
        _channel.QueueDeclare(_queueName, durable: true, exclusive: false, autoDelete: false);

        // Bind queue to exchange
        _channel.QueueBind(_queueName, _exchangeName, "task.completed");

        _logger.LogInformation("RabbitMQ Consumer initialized with queue: {QueueName}", _queueName);
    }

    private async Task StartConsuming(CancellationToken stoppingToken)
    {
        if (_channel == null) return;

        var consumer = new EventingBasicConsumer(_channel);
        consumer.Received += async (model, ea) =>
        {
            try
            {
                await ProcessMessage(ea);
                _channel.BasicAck(ea.DeliveryTag, false);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing message");
                _channel.BasicNack(ea.DeliveryTag, false, true);
            }
        };

        _channel.BasicConsume(_queueName, autoAck: false, consumer);

        _logger.LogInformation("Started consuming messages from queue: {QueueName}", _queueName);

        // Keep the service running
        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(1000, stoppingToken);
        }
    }

    private async Task ProcessMessage(BasicDeliverEventArgs ea)
    {
        var messageId = ea.BasicProperties.MessageId;
        
        using var scope = _serviceProvider.CreateScope();
        var idempotencyStore = scope.ServiceProvider.GetRequiredService<IdempotencyStore>();

        // Check for duplicate messages
        if (idempotencyStore.AlreadyProcessed(messageId))
        {
            _logger.LogWarning("Duplicate message detected: {MessageId}", messageId);
            return;
        }

        var body = ea.Body.ToArray();
        var message = Encoding.UTF8.GetString(body);
        var routingKey = ea.RoutingKey;

        _logger.LogInformation("Processing message: {MessageType} with routing key: {RoutingKey}", 
            ea.BasicProperties.Type, routingKey);

        switch (routingKey)
        {
            case "task.completed":
                await ProcessTaskCompletedMessage(message);
                break;
            default:
                _logger.LogWarning("Unknown routing key: {RoutingKey}", routingKey);
                break;
        }
    }

    private async Task ProcessTaskCompletedMessage(string message)
    {
        try
        {
            var taskCompletedMessage = JsonSerializer.Deserialize<TaskCompletedMessage>(message);
            if (taskCompletedMessage != null)
            {
                _logger.LogInformation("Task completed message handled: TaskId={TaskId}, TaskName={TaskName}, CompletedAt={CompletedAt}",
                    taskCompletedMessage.TaskId, taskCompletedMessage.TaskName, taskCompletedMessage.CompletedAt);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to deserialize task completed message: {Message}", message);
        }
    }

    public override void Dispose()
    {
        _channel?.Close();
        _channel?.Dispose();
        _connection?.Close();
        _connection?.Dispose();
        base.Dispose();
    }
}
