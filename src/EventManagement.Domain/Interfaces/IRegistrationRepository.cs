namespace EventManagement.Domain.Interfaces;

public interface IRegistrationRepository : IRepository<Entities.Registration>
{
    Task<bool> ExistsRegistrationAsync(Guid eventId, Guid userId, CancellationToken cancellationToken = default);

    Task<int> CountByEventAsync(Guid eventId, CancellationToken cancellationToken = default);

    Task<IEnumerable<Entities.Registration>> GetByUserAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<IEnumerable<Entities.Registration>> GetByEventAsync(Guid eventId, CancellationToken cancellationToken = default);
}
