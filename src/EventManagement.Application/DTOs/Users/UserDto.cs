namespace EventManagement.Application.DTOs.Users;

public record UserProfileDto
{
    public required Guid Id { get; init; }

    public required string FirstName { get; init; }

    public required string LastName { get; init; }

    public required string Email { get; init; }

    public string? Phone { get; init; }

    public required bool IsActive { get; init; }
}

public record UserSummaryDto
{
    public required Guid Id { get; init; }

    public required string FirstName { get; init; }

    public required string LastName { get; init; }

    public required string Email { get; init; }
}

public record UpdateUserDto
{
    public required string FirstName { get; init; }

    public required string LastName { get; init; }

    public string? Phone { get; init; }
}
