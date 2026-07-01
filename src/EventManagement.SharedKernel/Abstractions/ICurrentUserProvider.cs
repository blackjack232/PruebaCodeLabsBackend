namespace EventManagement.SharedKernel.Abstractions;

public interface ICurrentUserProvider
{
    Guid? GetCurrentUserId();

    string? GetCurrentUserEmail();

    string? GetCurrentUserRole();

    bool IsAuthenticated();
}
