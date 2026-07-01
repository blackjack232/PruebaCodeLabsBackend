namespace EventManagement.Domain.Interfaces;

using EventManagement.Domain.Entities;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);

    Task<User?> GetByEmailWithRolesAsync(string email, CancellationToken cancellationToken = default);
}
