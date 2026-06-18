namespace RoomBooking.Domain.Entities;

// Represents a scheduled meeting room reservation
public class Booking
{
    // Unique identifier for the booking
    public Guid Id { get; set; }
    // Foreign key linking to MeetingRoom
    public Guid RoomId { get; set; }
    // Meeting subject entered by the user
    public string Title { get; set; } = string.Empty;
    // When the meeting starts (office wall-clock time)
    public DateTime StartTime { get; set; }
    // When the meeting ends (office wall-clock time)
    public DateTime EndTime { get; set; }
    // True when cancelled — soft delete, excluded from listings and overlap checks
    public bool IsCancelled { get; set; }

    // Navigation property — loads related room data (name, location, coordinates)
    public MeetingRoom? Room { get; set; }
}
