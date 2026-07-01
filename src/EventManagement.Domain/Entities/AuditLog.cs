namespace EventManagement.Domain.Entities;

public class AuditLog : BaseEntity
{
    public Guid? UserId { get; set; }

    public string Action { get; set; } = default!;

    public string EntityName { get; set; } = default!;

    public Guid EntityId { get; set; }

    public string? OldValues { get; set; }

    public string? NewValues { get; set; }

    public AuditLog()
    {
    }

    public AuditLog(Guid? userId, string action, string entityName, Guid entityId, string? oldValues = null, string? newValues = null)
    {
        Id = Guid.NewGuid();
        UserId = userId;
        Action = action;
        EntityName = entityName;
        EntityId = entityId;
        OldValues = oldValues;
        NewValues = newValues;
        CreatedAt = DateTime.UtcNow;
        IsDeleted = false;
    }
}
