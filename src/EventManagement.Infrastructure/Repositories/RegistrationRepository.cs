namespace EventManagement.Infrastructure.Repositories;

using Microsoft.EntityFrameworkCore;
using EventManagement.Domain.Interfaces;
using EventManagement.Domain.Entities;
using EventManagement.Infrastructure.Persistence;

public class RegistrationRepository : Repository<Registration>, IRegistrationRepository
{
    public RegistrationRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<bool> ExistsRegistrationAsync(Guid eventId, Guid userId, CancellationToken cancellationToken = default)
    {
        return await GetQueryable()
            .AnyAsync(r => r.EventId == eventId && r.UserId == userId, cancellationToken);
    }

    public async Task<int> CountByEventAsync(Guid eventId, CancellationToken cancellationToken = default)
    {
        return await GetQueryable()
            .Where(r => r.EventId == eventId)
            .CountAsync(cancellationToken);
    }

    public async Task<IEnumerable<Registration>> GetByUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await GetQueryable()
            .Where(r => r.UserId == userId)
            .Include(r => r.Event)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Registration>> GetByEventAsync(Guid eventId, CancellationToken cancellationToken = default)
    {
        return await GetQueryable()
            .Where(r => r.EventId == eventId)
            .Include(r => r.User)
            .ToListAsync(cancellationToken);
    }

    private IQueryable<Registration> GetQueryable()
    {
        return _context.Set<Registration>().Where(r => !r.IsDeleted);
    }
}
