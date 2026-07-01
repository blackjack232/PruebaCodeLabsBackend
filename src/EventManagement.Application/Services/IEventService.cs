namespace EventManagement.Application.Services;

using EventManagement.Application.DTOs.Events;
using EventManagement.Application.Results;

public interface IEventService
{
    Task<OperationResult<IEnumerable<EventSummaryDto>>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<OperationResult<IEnumerable<EventSummaryDto>>> GetPublishedAsync(CancellationToken cancellationToken = default);

    Task<OperationResult<EventDetailDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<OperationResult<IEnumerable<EventSummaryDto>>> SearchAsync(
        string? searchTerm,
        Guid? categoryId,
        DateTime? startDate,
        DateTime? endDate,
        CancellationToken cancellationToken = default);

    Task<OperationResult<EventDetailDto>> CreateAsync(CreateEventRequestDto request, CancellationToken cancellationToken = default);

    Task<OperationResult<EventDetailDto>> UpdateAsync(Guid id, UpdateEventRequestDto request, CancellationToken cancellationToken = default);

    Task<OperationResult<bool>> DeleteAsync(Guid id, CancellationToken cancellationToken = default);

    Task<OperationResult<bool>> PublishAsync(Guid id, CancellationToken cancellationToken = default);

    Task<OperationResult<bool>> CancelAsync(Guid id, CancellationToken cancellationToken = default);

    Task<OperationResult<EventStatisticsDto>> GetStatisticsAsync(Guid eventId, CancellationToken cancellationToken = default);

    Task<OperationResult<EventStatisticsDetailDto>> GetStatisticsDetailAsync(Guid eventId, CancellationToken cancellationToken = default);
}
