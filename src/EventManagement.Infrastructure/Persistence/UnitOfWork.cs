namespace EventManagement.Infrastructure.Persistence;

using EventManagement.Domain.Interfaces;
using EventManagement.Domain.Entities;
using EventManagement.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction? _transaction;

    private IUserRepository? _userRepository;
    private IRepository<Role>? _roleRepository;
    private IRepository<UserRole>? _userRoleRepository;
    private IEventRepository? _eventRepository;
    private ICategoryRepository? _categoryRepository;
    private IRegistrationRepository? _registrationRepository;
    private IRefreshTokenRepository? _refreshTokenRepository;
    private IRepository<AuditLog>? _auditLogRepository;

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
    }

    public IUserRepository UserRepository => _userRepository ??= new UserRepository(_context);

    public IRepository<Role> RoleRepository => _roleRepository ??= new Repository<Role>(_context);

    public IRepository<UserRole> UserRoleRepository => _userRoleRepository ??= new Repository<UserRole>(_context);

    public IEventRepository EventRepository => _eventRepository ??= new EventRepository(_context);

    public ICategoryRepository CategoryRepository => _categoryRepository ??= new CategoryRepository(_context);

    public IRegistrationRepository RegistrationRepository => _registrationRepository ??= new RegistrationRepository(_context);

    public IRefreshTokenRepository RefreshTokenRepository => _refreshTokenRepository ??= new RefreshTokenRepository(_context);

    public IRepository<AuditLog> AuditLogRepository => _auditLogRepository ??= new Repository<AuditLog>(_context);

    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        _transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
    }

    public async Task CommitAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await _context.SaveChangesAsync(cancellationToken);
            await _transaction?.CommitAsync(cancellationToken)!;
        }
        catch
        {
            await RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task RollbackAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            if (_transaction is not null)
            {
                await _transaction.RollbackAsync(cancellationToken);
            }
        }
        finally
        {
            if (_transaction is not null)
            {
                await _transaction.DisposeAsync();
            }
            _transaction = null;
        }
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async ValueTask DisposeAsync()
    {
        if (_transaction is not null)
        {
            await _transaction.DisposeAsync();
        }
        await _context.DisposeAsync();
    }
}
