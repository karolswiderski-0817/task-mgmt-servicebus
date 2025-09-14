using System.Collections.Generic;
namespace TaskService.Infrastructure.Messaging;

public class IdempotencyStore
{
    private readonly HashSet<string> _processed = new();
    public bool AlreadyProcessed(string messageId)
    {
        lock (_processed)
        {
            if (_processed.Contains(messageId)) return true;
            _processed.Add(messageId);
            return false;
        }
    }
}
