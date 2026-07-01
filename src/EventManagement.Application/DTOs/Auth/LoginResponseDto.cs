namespace EventManagement.Application.DTOs.Auth;

public record UserDto
{
    public required Guid Id { get; init; }

    public required string FirstName { get; init; }

    public required string LastName { get; init; }

    public required string Email { get; init; }

    public required string Role { get; init; }
}

public record LoginResponseDto
{
    public required string AccessToken { get; init; }

    public required string RefreshToken { get; init; }

    public required int ExpiresIn { get; init; }

    public required UserDto User { get; init; }
}
