namespace RoomBooking.Application.DTOs;

// Request body for POST /api/bookings
public record CreateBookingRequest(
    Guid RoomId,
    string Title,
    DateTime StartTime,
    DateTime EndTime);
