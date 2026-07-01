namespace EventManagement.Domain.Entities;

using EventManagement.Domain.Enums;

public class Registration : BaseEntity
{
    public Guid EventId { get; set; }

    public Guid UserId { get; set; }

    public DateTime RegistrationDate { get; set; }

    public RegistrationStatus Status { get; set; }

    public string? Notes { get; set; }

    public Event Event { get; set; } = default!;

    public User User { get; set; } = default!;

    public Registration()
    {
    }

    public Registration(Guid eventId, Guid userId)
    {
        Id = Guid.NewGuid();
        EventId = eventId;
        UserId = userId;
        RegistrationDate = DateTime.UtcNow;
        Status = RegistrationStatus.Pending;
        CreatedAt = DateTime.UtcNow;
        IsDeleted = false;
    }

    public void Confirm()
    {
        if (Status != RegistrationStatus.Pending)
            throw new InvalidOperationException("Only pending registrations can be confirmed.");

        Status = RegistrationStatus.Confirmed;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Cancel()
    {
        if (Status == RegistrationStatus.Cancelled || Status == RegistrationStatus.Attended)
            throw new InvalidOperationException("Cannot cancel an already cancelled or attended registration.");

        Status = RegistrationStatus.Cancelled;
        UpdatedAt = DateTime.UtcNow;
    }
}
