namespace EventManagement.Application.DTOs.Registrations;

public record CreateRegistrationRequestDto
{
    public required Guid EventId { get; init; }

    public string? Notes { get; init; }
}

public record RegistrationDto
{
    public required Guid Id { get; init; }

    public required Guid EventId { get; init; }

    public required Guid UserId { get; init; }

    public required DateTime RegistrationDate { get; init; }

    public required string Status { get; init; }

    public string? Notes { get; init; }
}

public record RegistrationSummaryDto
{
    public required Guid Id { get; init; }

    public required string EventName { get; init; }

    public required DateTime RegistrationDate { get; init; }

    public required string Status { get; init; }
}
