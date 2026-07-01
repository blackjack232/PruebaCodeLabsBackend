namespace EventManagement.Domain.Entities;

using EventManagement.Domain.Enums;

public class Event : BaseEntity
{
    public Guid CategoryId { get; set; }

    public string Title { get; set; } = default!;

    public string Description { get; set; } = default!;

    public string Location { get; set; } = default!;

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public int Capacity { get; set; }

    public int AvailableSeats { get; set; }

    public string? ImageUrl { get; set; }

    public EventStatus Status { get; set; }

    public Category Category { get; set; } = default!;

    public ICollection<Registration> Registrations { get; set; } = new List<Registration>();

    public Event()
    {
    }

    public Event(Guid id) : base(id)
    {
    }

    public bool HasAvailableSeats() => AvailableSeats > 0;

    public void Publish()
    {
        if (Status != EventStatus.Draft)
            throw new InvalidOperationException("Only draft events can be published.");

        Status = EventStatus.Published;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Cancel()
    {
        if (Status == EventStatus.Cancelled || Status == EventStatus.Completed)
            throw new InvalidOperationException("Cannot cancel a completed or already cancelled event.");

        Status = EventStatus.Cancelled;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Update(string title, string description, string location, DateTime startDate, DateTime endDate, int capacity)
    {
        if (Status == EventStatus.Completed)
            throw new InvalidOperationException("Cannot update a completed event.");

        Title = title;
        Description = description;
        Location = location;
        StartDate = startDate;
        EndDate = endDate;

        if (capacity < Capacity - AvailableSeats)
            throw new InvalidOperationException("Cannot reduce capacity below current registrations.");

        int difference = capacity - Capacity;
        Capacity = capacity;
        AvailableSeats += difference;

        UpdatedAt = DateTime.UtcNow;
    }

    public void RegisterParticipant()
    {
        if (!HasAvailableSeats())
            throw new InvalidOperationException("No available seats for this event.");

        AvailableSeats--;
    }

    public void CancelParticipant()
    {
        if (AvailableSeats < Capacity)
            AvailableSeats++;
    }
}
