namespace EventManagement.Application.Services;

using EventManagement.Application.DTOs.Registrations;
using EventManagement.Application.Results;
using EventManagement.Domain.Interfaces;
using AutoMapper;

public class RegistrationService : IRegistrationService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public RegistrationService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<OperationResult<RegistrationDto>> RegisterAsync(
        CreateRegistrationRequestDto request,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        // Verificar que el evento existe y tiene asientos disponibles
        var eventExists = await _unitOfWork.EventRepository.ExistsAsync(request.EventId, cancellationToken);
        if (!eventExists)
            return OperationResult<RegistrationDto>.NotFoundResult("Evento no encontrado");

        var hasSeats = await _unitOfWork.EventRepository.HasAvailableSeatsAsync(request.EventId, cancellationToken);
        if (!hasSeats)
            return OperationResult<RegistrationDto>.ConflictResult("No hay asientos disponibles");

        // Verificar que no está registrado ya
        var alreadyRegistered = await _unitOfWork.RegistrationRepository.ExistsRegistrationAsync(
            request.EventId, userId, cancellationToken);
        if (alreadyRegistered)
            return OperationResult<RegistrationDto>.ConflictResult("El usuario ya está registrado en este evento");

        // Crear registro
        var registration = new Domain.Entities.Registration
        {
            EventId = request.EventId,
            UserId = userId,
            Status = Domain.Enums.RegistrationStatus.Confirmed,
            RegistrationDate = DateTime.Now
        };

        await _unitOfWork.RegistrationRepository.AddAsync(registration, cancellationToken);

        // Actualizar asientos disponibles del evento
        await _unitOfWork.EventRepository.UpdateAvailableSeatsAsync(request.EventId, 1, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var registrationDto = _mapper.Map<RegistrationDto>(registration);
        return OperationResult<RegistrationDto>.CreatedResult(registrationDto);
    }

    public async Task<OperationResult<IEnumerable<RegistrationSummaryDto>>> GetMyRegistrationsAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var registrations = await _unitOfWork.RegistrationRepository.GetByUserAsync(userId, cancellationToken);
        var registrationDtos = _mapper.Map<IEnumerable<RegistrationSummaryDto>>(registrations);
        return OperationResult<IEnumerable<RegistrationSummaryDto>>.SuccessResult(registrationDtos);
    }

    public async Task<OperationResult<IEnumerable<RegistrationSummaryDto>>> GetEventRegistrationsAsync(
        Guid eventId,
        CancellationToken cancellationToken = default)
    {
        var registrations = await _unitOfWork.RegistrationRepository.GetByEventAsync(eventId, cancellationToken);
        var registrationDtos = _mapper.Map<IEnumerable<RegistrationSummaryDto>>(registrations);
        return OperationResult<IEnumerable<RegistrationSummaryDto>>.SuccessResult(registrationDtos);
    }

    public async Task<OperationResult<bool>> CancelRegistrationAsync(
        Guid registrationId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var registration = await _unitOfWork.RegistrationRepository.GetByIdAsync(registrationId, cancellationToken);

        if (registration == null)
            return OperationResult<bool>.NotFoundResult("Registro no encontrado");

        if (registration.UserId != userId)
            return OperationResult<bool>.ForbiddenResult("No tienes permiso para cancelar este registro");

        _unitOfWork.RegistrationRepository.Delete(registration);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return OperationResult<bool>.SuccessResult(true);
    }

    public async Task<OperationResult<bool>> AdminDeleteRegistrationAsync(
        Guid registrationId,
        CancellationToken cancellationToken = default)
    {
        var registration = await _unitOfWork.RegistrationRepository.GetByIdAsync(registrationId, cancellationToken);

        if (registration == null)
            return OperationResult<bool>.NotFoundResult("Registro no encontrado");

        var eventEntity = await _unitOfWork.EventRepository.GetByIdAsync(registration.EventId, cancellationToken);
        if (eventEntity != null)
        {
            eventEntity.AvailableSeats += 1;
            _unitOfWork.EventRepository.Update(eventEntity);
        }

        _unitOfWork.RegistrationRepository.Delete(registration);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return OperationResult<bool>.SuccessResult(true);
    }
}
