namespace EventManagement.Application.Services;

using EventManagement.Application.DTOs.Registrations;
using EventManagement.Application.Results;

public interface IRegistrationService
{
    Task<OperationResult<RegistrationDto>> RegisterAsync(CreateRegistrationRequestDto request, Guid userId, CancellationToken cancellationToken = default);

    Task<OperationResult<IEnumerable<RegistrationSummaryDto>>> GetMyRegistrationsAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<OperationResult<IEnumerable<RegistrationSummaryDto>>> GetEventRegistrationsAsync(Guid eventId, CancellationToken cancellationToken = default);

    Task<OperationResult<bool>> CancelRegistrationAsync(Guid registrationId, Guid userId, CancellationToken cancellationToken = default);

    Task<OperationResult<bool>> AdminDeleteRegistrationAsync(Guid registrationId, CancellationToken cancellationToken = default);
}
