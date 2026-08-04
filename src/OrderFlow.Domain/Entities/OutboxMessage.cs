using OrderFlow.Domain.Common;

namespace OrderFlow.Domain.Entities;

/// <summary>
/// Written in the same database transaction as the business change it describes.
/// A separate background service polls unprocessed rows and dispatches their side
/// effects, so failures after the commit can be retried without losing the event.
/// </summary>
public class OutboxMessage : BaseEntity
{
    public string Type { get; private set; } = default!;
    public string Payload { get; private set; } = default!;
    public DateTime OccurredAtUtc { get; private set; } = DateTime.UtcNow;
    public DateTime? ProcessedAtUtc { get; private set; }
    public DateTime? FailedAtUtc { get; private set; }
    public int Attempts { get; private set; }
    public string? LastError { get; private set; }

    private OutboxMessage() { }

    public static OutboxMessage Create(string type, string payloadJson)
    {
        if (string.IsNullOrWhiteSpace(type))
            throw new ArgumentException("Outbox message type is required.", nameof(type));
        if (string.IsNullOrWhiteSpace(payloadJson))
            throw new ArgumentException("Outbox message payload is required.", nameof(payloadJson));

        return new OutboxMessage
        {
            Type = type.Trim(),
            Payload = payloadJson
        };
    }

    public bool IsProcessed => ProcessedAtUtc.HasValue;
    public bool IsDeadLettered => FailedAtUtc.HasValue;

    public void MarkProcessed()
    {
        ProcessedAtUtc = DateTime.UtcNow;
        LastError = null;
    }

    public void RegisterFailure(string error)
    {
        Attempts++;
        LastError = error;
    }

    public void MarkDeadLettered(string error)
    {
        Attempts++;
        LastError = error;
        FailedAtUtc = DateTime.UtcNow;
    }
}
