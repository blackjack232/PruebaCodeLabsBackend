namespace EventManagement.Infrastructure.Repositories;

using Microsoft.EntityFrameworkCore;
using EventManagement.Domain.Interfaces;
using EventManagement.Domain.Entities;
using EventManagement.Domain.Enums;
using EventManagement.Infrastructure.Persistence;

public class EventRepository : Repository<Event>, IEventRepository
{
    public EventRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Event>> GetPublishedAsync(CancellationToken cancellationToken = default)
    {
        return await GetQueryable()
            .Where(e => e.Status == EventStatus.Published && e.StartDate > DateTime.UtcNow)
            .ToListAsync(cancellationToken);
    }

    public async Task<Event?> GetDetailAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await GetQueryable()
            .Include(e => e.Category)
            .Include(e => e.Registrations)
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<Event>> SearchAsync(
        string? searchTerm,
        Guid? categoryId,
        DateTime? startDate,
        DateTime? endDate,
        CancellationToken cancellationToken = default)
    {
        var query = GetQueryable().AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(e => e.Title.Contains(searchTerm) || e.Description.Contains(searchTerm));
        }

        if (categoryId.HasValue)
        {
            query = query.Where(e => e.CategoryId == categoryId);
        }

        if (startDate.HasValue)
        {
            query = query.Where(e => e.StartDate >= startDate);
        }

        if (endDate.HasValue)
        {
            query = query.Where(e => e.EndDate <= endDate);
        }

        return await query.ToListAsync(cancellationToken);
    }

    public async Task<bool> HasAvailableSeatsAsync(Guid eventId, CancellationToken cancellationToken = default)
    {
        var eventEntity = await GetByIdAsync(eventId, cancellationToken);
        return eventEntity?.HasAvailableSeats() ?? false;
    }

    public async Task UpdateAvailableSeatsAsync(Guid eventId, int seatsToDeduct, CancellationToken cancellationToken = default)
    {
        var eventEntity = await GetByIdAsync(eventId, cancellationToken);
        if (eventEntity != null)
        {
            eventEntity.RegisterParticipant();
            Update(eventEntity);
        }
    }

    private IQueryable<Event> GetQueryable()
    {
        return _context.Set<Event>().Where(e => !e.IsDeleted);
    }
}
