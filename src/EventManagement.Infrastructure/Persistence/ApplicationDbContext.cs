namespace EventManagement.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;
using EventManagement.Domain.Entities;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; } = default!;

    public DbSet<Role> Roles { get; set; } = default!;

    public DbSet<UserRole> UserRoles { get; set; } = default!;

    public DbSet<Event> Events { get; set; } = default!;

    public DbSet<Category> Categories { get; set; } = default!;

    public DbSet<Registration> Registrations { get; set; } = default!;

    public DbSet<RefreshToken> RefreshTokens { get; set; } = default!;

    public DbSet<AuditLog> AuditLogs { get; set; } = default!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure RowVersion for all entities inheriting from BaseEntity
        foreach (var entity in modelBuilder.Model.GetEntityTypes())
        {
            var rowVersionProperty = entity.FindProperty("RowVersion");
            if (rowVersionProperty != null)
            {
                rowVersionProperty.IsNullable = true;
                rowVersionProperty.SetDefaultValue(new byte[] { });
            }
        }
    }
}
