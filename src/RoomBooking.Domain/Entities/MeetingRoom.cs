namespace RoomBooking.Domain.Entities;

// Represents a bookable meeting room in the office
public class MeetingRoom
{
    // Unique identifier for the room
    public Guid Id { get; set; }
    // Display name shown in the UI (e.g. "Boardroom")
    public string Name { get; set; } = string.Empty;
    // Maximum number of people the room holds
    public int Capacity { get; set; }
    // Human-readable location description for the UI and map popup
    public string Location { get; set; } = string.Empty;
    // GPS latitude used by the Leaflet map
    public double Latitude { get; set; }
    // GPS longitude used by the Leaflet map
    public double Longitude { get; set; }
}
