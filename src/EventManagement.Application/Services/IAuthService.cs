namespace EventManagement.Application.Services;

using EventManagement.Application.DTOs.Auth;
using EventManagement.Application.Results;

public interface IAuthService
{
    Task<OperationResult<LoginResponseDto>> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default);

    Task<OperationResult<RefreshTokenResponseDto>> RefreshTokenAsync(RefreshTokenRequestDto request, CancellationToken cancellationToken = default);

    Task<OperationResult<bool>> LogoutAsync(Guid userId, CancellationToken cancellationToken = default);
}
