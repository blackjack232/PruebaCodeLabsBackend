namespace EventManagement.Application.DTOs.Auth;

public record RefreshTokenRequestDto
{
    public required string RefreshToken { get; init; }
}

public record RefreshTokenResponseDto
{
    public required string AccessToken { get; init; }

    public required int ExpiresIn { get; init; }
}
