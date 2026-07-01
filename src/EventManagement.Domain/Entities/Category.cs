namespace EventManagement.Domain.Entities;

public class Category : BaseEntity
{
    public string Name { get; set; } = default!;

    public string? Description { get; set; }

    public ICollection<Event> Events { get; set; } = new List<Event>();

    public Category()
    {
    }

    public Category(Guid id) : base(id)
    {
    }

    public Category(string name, string? description = null)
    {
        Id = Guid.NewGuid();
        Name = name;
        Description = description;
        CreatedAt = DateTime.UtcNow;
        IsDeleted = false;
    }
}
