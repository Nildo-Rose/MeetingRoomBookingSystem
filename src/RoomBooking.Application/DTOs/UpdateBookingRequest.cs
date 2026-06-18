namespace RoomBooking.Application.DTOs;

// Request body for PUT /api/bookings/{id}
public record UpdateBookingRequest(
    Guid RoomId,
    string Title,
    DateTime StartTime,
    DateTime EndTime);
