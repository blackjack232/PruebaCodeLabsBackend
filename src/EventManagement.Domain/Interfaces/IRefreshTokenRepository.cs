namespace EventManagement.Domain.Interfaces;

using EventManagement.Domain.Entities;

public interface IRefreshTokenRepository : IRepository<RefreshToken>
{
    Task<RefreshToken?> GetByTokenAsync(string token, CancellationToken cancellationToken = default);
}
