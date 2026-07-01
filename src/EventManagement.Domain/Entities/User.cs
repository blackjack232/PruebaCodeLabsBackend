namespace EventManagement.Domain.Entities;

public class User : BaseEntity
{
    public string FirstName { get; set; } = default!;

    public string LastName { get; set; } = default!;

    public string Email { get; set; } = default!;

    public string PasswordHash { get; set; } = default!;

    public string? Phone { get; set; }

    public bool IsActive { get; set; }

    public ICollection<Registration> Registrations { get; set; } = new List<Registration>();

    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();

    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();

    public User()
    {
    }

    public User(Guid id) : base(id)
    {
    }

    public string GetFullName() => $"{FirstName} {LastName}".Trim();
}
