namespace EventManagement.Application.DTOs.Events;

public record CreateEventRequestDto
{
    public required string Title { get; init; }

    public required string Description { get; init; }

    public required string Location { get; init; }

    public required DateTime StartDate { get; init; }

    public required DateTime EndDate { get; init; }

    public required int Capacity { get; init; }

    public required Guid CategoryId { get; init; }

    public string? ImageUrl { get; init; }
}

public record UpdateEventRequestDto
{
    public required string Title { get; init; }

    public required string Description { get; init; }

    public required string Location { get; init; }

    public required DateTime StartDate { get; init; }

    public required DateTime EndDate { get; init; }

    public required int Capacity { get; init; }

    public required Guid CategoryId { get; init; }

    public string? ImageUrl { get; init; }
}
