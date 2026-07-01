namespace EventManagement.Application.Services;

using EventManagement.Application.DTOs.Users;
using EventManagement.Application.Results;

public interface IUserService
{
    Task<OperationResult<UserProfileDto>> GetProfileAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<OperationResult<UserProfileDto>> UpdateProfileAsync(Guid userId, UpdateUserDto request, CancellationToken cancellationToken = default);

    Task<OperationResult<bool>> ChangePasswordAsync(Guid userId, string currentPassword, string newPassword, CancellationToken cancellationToken = default);

    Task<OperationResult<IEnumerable<UserProfileDto>>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<OperationResult<bool>> DeleteAsync(Guid userId, CancellationToken cancellationToken = default);
}
