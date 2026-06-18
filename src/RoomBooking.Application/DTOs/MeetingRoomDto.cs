namespace RoomBooking.Application.DTOs;

// API response shape for GET /api/rooms
public record MeetingRoomDto(Guid Id, string Name, int Capacity, string Location, double Latitude, double Longitude);
