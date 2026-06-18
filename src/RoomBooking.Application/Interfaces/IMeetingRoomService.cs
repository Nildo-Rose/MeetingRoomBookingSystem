using RoomBooking.Application.DTOs;

namespace RoomBooking.Application.Interfaces;

// Application-layer contract for listing meeting rooms
public interface IMeetingRoomService
{
    // Returns all rooms from the database (seeded on startup)
    Task<IReadOnlyList<MeetingRoomDto>> GetAllAsync(CancellationToken cancellationToken = default);

    // Returns one room or null if the id does not exist
    Task<MeetingRoomDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
