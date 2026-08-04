using Microsoft.EntityFrameworkCore;
using OrderFlow.Infrastructure.Persistence;

namespace OrderFlow.Worker;

public sealed class OutboxProcessor
{
    public const int MaxAttempts = 5;
    private const int BatchSize = 20;

    private readonly ApplicationDbContext _db;
    private readonly IOutboxMessageDispatcher _dispatcher;
    private readonly ILogger<OutboxProcessor> _logger;

    public OutboxProcessor(
        ApplicationDbContext db,
        IOutboxMessageDispatcher dispatcher,
        ILogger<OutboxProcessor> logger)
    {
        _db = db;
        _dispatcher = dispatcher;
        _logger = logger;
    }

    public async Task<int> ProcessBatchAsync(CancellationToken cancellationToken)
    {
        var pending = await _db.OutboxMessages
            .Where(message => message.ProcessedAtUtc == null && message.FailedAtUtc == null)
            .OrderBy(message => message.OccurredAtUtc)
            .Take(BatchSize)
            .ToListAsync(cancellationToken);

        foreach (var message in pending)
        {
            try
            {
                await _dispatcher.DispatchAsync(message, cancellationToken);
                message.MarkProcessed();
            }
            catch (Exception ex)
            {
                if (message.Attempts + 1 >= MaxAttempts)
                {
                    message.MarkDeadLettered(ex.Message);
                    _logger.LogError(
                        ex,
                        "Outbox message {MessageId} was moved to dead-letter after {Attempts} attempts.",
                        message.Id,
                        message.Attempts);
                }
                else
                {
                    message.RegisterFailure(ex.Message);
                    _logger.LogWarning(
                        ex,
                        "Outbox message {MessageId} failed on attempt {Attempts} and will be retried.",
                        message.Id,
                        message.Attempts);
                }
            }
        }

        if (pending.Count > 0)
            await _db.SaveChangesAsync(cancellationToken);

        return pending.Count;
    }
}
