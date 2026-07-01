namespace EventManagement.Application.DTOs.Events;

public record EventRegistrationDetailDto
{
    public required Guid Id { get; init; }
    public required string UserName { get; init; }
    public required string UserEmail { get; init; }
    public required DateTime RegistrationDate { get; init; }
    public required string Status { get; init; }
}

public record EventStatisticsDetailDto
{
    public required Guid EventId { get; init; }
    public required string EventName { get; init; }
    public required int Capacity { get; init; }
    public required int TotalRegistrations { get; init; }
    public required int AvailableSeats { get; init; }
    public required decimal OccupancyPercentage { get; init; }
    public required List<EventRegistrationDetailDto> Registrations { get; init; }
}
