namespace RoomBooking.Application.DTOs;

// API response shape for GET/POST/PUT /api/bookings
public record BookingDto(
    Guid Id,
    Guid RoomId,
    string RoomName,
    string RoomLocation,
    double RoomLatitude,
    double RoomLongitude,
    string Title,
    DateTime StartTime,
    DateTime EndTime,
    bool IsCancelled);
