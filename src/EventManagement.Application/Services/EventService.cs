namespace EventManagement.Application.Services;

using EventManagement.Application.DTOs.Events;
using EventManagement.Application.Results;
using EventManagement.Domain.Interfaces;
using AutoMapper;

public class EventService : IEventService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public EventService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<OperationResult<IEnumerable<EventSummaryDto>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var events = await _unitOfWork.EventRepository.GetAllAsync(cancellationToken);
        var eventDtos = _mapper.Map<IEnumerable<EventSummaryDto>>(events);
        return OperationResult<IEnumerable<EventSummaryDto>>.SuccessResult(eventDtos);
    }

    public async Task<OperationResult<IEnumerable<EventSummaryDto>>> GetPublishedAsync(CancellationToken cancellationToken = default)
    {
        var events = await _unitOfWork.EventRepository.GetPublishedAsync(cancellationToken);
        var eventDtos = _mapper.Map<IEnumerable<EventSummaryDto>>(events);
        return OperationResult<IEnumerable<EventSummaryDto>>.SuccessResult(eventDtos);
    }

    public async Task<OperationResult<EventDetailDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var eventEntity = await _unitOfWork.EventRepository.GetDetailAsync(id, cancellationToken);

        if (eventEntity == null)
            return OperationResult<EventDetailDto>.NotFoundResult("Evento no encontrado");

        var eventDto = _mapper.Map<EventDetailDto>(eventEntity);
        return OperationResult<EventDetailDto>.SuccessResult(eventDto);
    }

    public async Task<OperationResult<IEnumerable<EventSummaryDto>>> SearchAsync(
        string? searchTerm,
        Guid? categoryId,
        DateTime? startDate,
        DateTime? endDate,
        CancellationToken cancellationToken = default)
    {
        var events = await _unitOfWork.EventRepository.SearchAsync(searchTerm, categoryId, startDate, endDate, cancellationToken);
        var eventDtos = _mapper.Map<IEnumerable<EventSummaryDto>>(events);
        return OperationResult<IEnumerable<EventSummaryDto>>.SuccessResult(eventDtos);
    }

    public async Task<OperationResult<EventDetailDto>> CreateAsync(CreateEventRequestDto request, CancellationToken cancellationToken = default)
    {
        var eventEntity = _mapper.Map<Domain.Entities.Event>(request);

        await _unitOfWork.EventRepository.AddAsync(eventEntity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var eventDto = _mapper.Map<EventDetailDto>(eventEntity);
        return OperationResult<EventDetailDto>.CreatedResult(eventDto);
    }

    public async Task<OperationResult<EventDetailDto>> UpdateAsync(Guid id, UpdateEventRequestDto request, CancellationToken cancellationToken = default)
    {
        var eventEntity = await _unitOfWork.EventRepository.GetByIdAsync(id, cancellationToken);

        if (eventEntity == null)
            return OperationResult<EventDetailDto>.NotFoundResult("Evento no encontrado");

        _mapper.Map(request, eventEntity);
        _unitOfWork.EventRepository.Update(eventEntity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var eventDto = _mapper.Map<EventDetailDto>(eventEntity);
        return OperationResult<EventDetailDto>.SuccessResult(eventDto);
    }

    public async Task<OperationResult<bool>> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var eventEntity = await _unitOfWork.EventRepository.GetByIdAsync(id, cancellationToken);

        if (eventEntity == null)
            return OperationResult<bool>.NotFoundResult("Evento no encontrado");

        _unitOfWork.EventRepository.Delete(eventEntity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return OperationResult<bool>.SuccessResult(true);
    }

    public async Task<OperationResult<bool>> PublishAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var eventEntity = await _unitOfWork.EventRepository.GetByIdAsync(id, cancellationToken);

        if (eventEntity == null)
            return OperationResult<bool>.NotFoundResult("Evento no encontrado");

        eventEntity.Publish();
        _unitOfWork.EventRepository.Update(eventEntity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return OperationResult<bool>.SuccessResult(true);
    }

    public async Task<OperationResult<bool>> CancelAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var eventEntity = await _unitOfWork.EventRepository.GetByIdAsync(id, cancellationToken);

        if (eventEntity == null)
            return OperationResult<bool>.NotFoundResult("Evento no encontrado");

        eventEntity.Cancel();
        _unitOfWork.EventRepository.Update(eventEntity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return OperationResult<bool>.SuccessResult(true);
    }

    public async Task<OperationResult<EventStatisticsDto>> GetStatisticsAsync(Guid eventId, CancellationToken cancellationToken = default)
    {
        var eventEntity = await _unitOfWork.EventRepository.GetByIdAsync(eventId, cancellationToken);

        if (eventEntity == null)
            return OperationResult<EventStatisticsDto>.NotFoundResult("Evento no encontrado");

        var registrationCount = await _unitOfWork.RegistrationRepository.CountByEventAsync(eventId, cancellationToken);
        var occupancyPercentage = eventEntity.Capacity > 0
            ? ((eventEntity.Capacity - eventEntity.AvailableSeats) / (decimal)eventEntity.Capacity) * 100
            : 0;

        var statistics = new EventStatisticsDto
        {
            EventId = eventId,
            EventName = eventEntity.Title,
            TotalRegistrations = registrationCount,
            Capacity = eventEntity.Capacity,
            AvailableSeats = eventEntity.AvailableSeats,
            OccupancyPercentage = occupancyPercentage
        };

        return OperationResult<EventStatisticsDto>.SuccessResult(statistics);
    }

    public async Task<OperationResult<EventStatisticsDetailDto>> GetStatisticsDetailAsync(Guid eventId, CancellationToken cancellationToken = default)
    {
        var eventEntity = await _unitOfWork.EventRepository.GetByIdAsync(eventId, cancellationToken);

        if (eventEntity == null)
            return OperationResult<EventStatisticsDetailDto>.NotFoundResult("Evento no encontrado");

        var registrations = await _unitOfWork.RegistrationRepository.GetByEventAsync(eventId, cancellationToken);

        var occupancyPercentage = eventEntity.Capacity > 0
            ? ((decimal)(eventEntity.Capacity - eventEntity.AvailableSeats) / eventEntity.Capacity) * 100
            : 0;

        var registrationDtos = _mapper.Map<List<EventRegistrationDetailDto>>(registrations);

        var dto = new EventStatisticsDetailDto
        {
            EventId = eventEntity.Id,
            EventName = eventEntity.Title,
            Capacity = eventEntity.Capacity,
            TotalRegistrations = registrations.Count(),
            AvailableSeats = eventEntity.AvailableSeats,
            OccupancyPercentage = occupancyPercentage,
            Registrations = registrationDtos
        };

        return OperationResult<EventStatisticsDetailDto>.SuccessResult(dto);
    }
}
