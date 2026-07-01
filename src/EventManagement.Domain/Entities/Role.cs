namespace EventManagement.Domain.Entities;

public class Role : BaseEntity
{
    public string Name { get; set; } = default!;

    public string? Description { get; set; }

    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();

    public Role()
    {
    }

    public Role(Guid id) : base(id)
    {
    }

    public Role(string name, string? description = null)
    {
        Id = Guid.NewGuid();
        Name = name;
        Description = description;
        CreatedAt = DateTime.UtcNow;
        IsDeleted = false;
    }
}
