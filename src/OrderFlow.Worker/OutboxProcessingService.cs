namespace OrderFlow.Worker;

/// <summary>
/// Polls OutboxMessages every few seconds and dispatches each one to the configured
/// side-effect handler. The local demo handler records delivery in structured logs.
/// A message is only marked processed after the side effect succeeds; on failure Attempts
/// is incremented and it's retried on the next tick, up to MaxAttempts before being left
/// as dead-lettered.
/// </summary>
public class OutboxProcessingService : BackgroundService
{
    private static readonly TimeSpan PollInterval = TimeSpan.FromSeconds(5);

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<OutboxProcessingService> _logger;

    public OutboxProcessingService(IServiceScopeFactory scopeFactory, ILogger<OutboxProcessingService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessBatchAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Outbox batch processing failed unexpectedly.");
            }

            await Task.Delay(PollInterval, stoppingToken);
        }
    }

    private async Task ProcessBatchAsync(CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var processor = scope.ServiceProvider.GetRequiredService<OutboxProcessor>();
        await processor.ProcessBatchAsync(ct);
    }
}
