using OrderFlow.Domain.Entities;

namespace OrderFlow.Worker;

public interface IOutboxMessageDispatcher
{
    Task DispatchAsync(OutboxMessage message, CancellationToken cancellationToken);
}

public sealed class LoggingOutboxMessageDispatcher : IOutboxMessageDispatcher
{
    private readonly ILogger<LoggingOutboxMessageDispatcher> _logger;

    public LoggingOutboxMessageDispatcher(ILogger<LoggingOutboxMessageDispatcher> logger) => _logger = logger;

    public Task DispatchAsync(OutboxMessage message, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Delivered outbox message {MessageId} of type {MessageType}: {Payload}",
            message.Id,
            message.Type,
            message.Payload);

        return Task.CompletedTask;
    }
}
