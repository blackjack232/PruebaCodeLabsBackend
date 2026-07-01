namespace EventManagement.Application.DTOs.Events;

public record EventDetailDto
{
    public required Guid Id { get; init; }

    public required string Title { get; init; }

    public required string Description { get; init; }

    public required DateTime StartDate { get; init; }

    public required DateTime EndDate { get; init; }

    public required string Location { get; init; }

    public required int Capacity { get; init; }

    public required int AvailableSeats { get; init; }

    public required string? ImageUrl { get; init; }

    public required string CategoryName { get; init; }

    public required string Status { get; init; }

    public required DateTime CreatedAt { get; init; }

    public required DateTime? UpdatedAt { get; init; }
}
