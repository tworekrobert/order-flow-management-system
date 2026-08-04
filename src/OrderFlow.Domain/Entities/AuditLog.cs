using OrderFlow.Domain.Common;

namespace OrderFlow.Domain.Entities;

public class AuditLog : BaseEntity
{
    public Guid? UserId { get; private set; }
    public string Action { get; private set; } = default!;
    public string EntityType { get; private set; } = default!;
    public Guid EntityId { get; private set; }
    public DateTime TimestampUtc { get; private set; } = DateTime.UtcNow;
    public string? Metadata { get; private set; }

    private AuditLog() { }

    public static AuditLog Record(Guid? userId, string action, string entityType, Guid entityId, string? metadata = null)
    {
        if (string.IsNullOrWhiteSpace(action))
            throw new ArgumentException("Audit action is required.", nameof(action));
        if (string.IsNullOrWhiteSpace(entityType))
            throw new ArgumentException("Audit entity type is required.", nameof(entityType));
        if (entityId == Guid.Empty)
            throw new ArgumentException("Audit entity id is required.", nameof(entityId));

        return new AuditLog
        {
            UserId = userId,
            Action = action.Trim(),
            EntityType = entityType.Trim(),
            EntityId = entityId,
            Metadata = metadata
        };
    }
}
