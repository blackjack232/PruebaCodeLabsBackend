namespace EventManagement.Domain.Entities;

public abstract class BaseEntity
{
    public Guid Id { get; protected set; }

    public DateTime CreatedAt { get; protected set; }

    public DateTime? UpdatedAt { get; set; }

    public DateTime? DeletedAt { get; set; }

    public bool IsDeleted { get; set; }

    public byte[]? RowVersion { get; protected set; } = new byte[] { };

    protected BaseEntity()
    {
        RowVersion = new byte[] { };
    }

    protected BaseEntity(Guid id)
    {
        Id = id;
        CreatedAt = DateTime.UtcNow;
        IsDeleted = false;
        RowVersion = new byte[] { };
    }
}
