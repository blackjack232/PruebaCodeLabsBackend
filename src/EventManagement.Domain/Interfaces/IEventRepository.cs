namespace EventManagement.Domain.Interfaces;

public interface IEventRepository : IRepository<Entities.Event>
{
    Task<IEnumerable<Entities.Event>> GetPublishedAsync(CancellationToken cancellationToken = default);

    Task<Entities.Event?> GetDetailAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IEnumerable<Entities.Event>> SearchAsync(
        string? searchTerm,
        Guid? categoryId,
        DateTime? startDate,
        DateTime? endDate,
        CancellationToken cancellationToken = default);

    Task<bool> HasAvailableSeatsAsync(Guid eventId, CancellationToken cancellationToken = default);

    Task UpdateAvailableSeatsAsync(Guid eventId, int seatsToDeduct, CancellationToken cancellationToken = default);
}
