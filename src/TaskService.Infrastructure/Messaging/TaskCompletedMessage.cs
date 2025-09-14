using System;

namespace TaskService.Infrastructure.Messaging;

public record TaskCompletedMessage(int TaskId, string TaskName, DateTime CompletedAt);
