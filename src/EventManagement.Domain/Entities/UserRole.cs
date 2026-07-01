namespace EventManagement.Domain.Entities;

public class UserRole : BaseEntity
{
    public Guid UserId { get; set; }

    public Guid RoleId { get; set; }

    public User User { get; set; } = default!;

    public Role Role { get; set; } = default!;

    public UserRole()
    {
    }

    public UserRole(Guid userId, Guid roleId)
    {
        Id = Guid.NewGuid();
        UserId = userId;
        RoleId = roleId;
        CreatedAt = DateTime.UtcNow;
        IsDeleted = false;
    }
}
