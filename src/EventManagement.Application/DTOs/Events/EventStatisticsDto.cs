namespace EventManagement.Application.DTOs.Events;

public record EventStatisticsDto
{
    public required Guid EventId { get; init; }

    public required string EventName { get; init; }

    public required int TotalRegistrations { get; init; }

    public required int Capacity { get; init; }

    public required int AvailableSeats { get; init; }

    public required decimal OccupancyPercentage { get; init; }
}
