namespace EventManagement.Domain.Interfaces;

public interface IUnitOfWork : IAsyncDisposable
{
    IUserRepository UserRepository { get; }

    IRepository<Entities.Role> RoleRepository { get; }

    IRepository<Entities.UserRole> UserRoleRepository { get; }

    IEventRepository EventRepository { get; }

    ICategoryRepository CategoryRepository { get; }

    IRegistrationRepository RegistrationRepository { get; }

    IRefreshTokenRepository RefreshTokenRepository { get; }

    IRepository<Entities.AuditLog> AuditLogRepository { get; }

    Task BeginTransactionAsync(CancellationToken cancellationToken = default);

    Task CommitAsync(CancellationToken cancellationToken = default);

    Task RollbackAsync(CancellationToken cancellationToken = default);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
