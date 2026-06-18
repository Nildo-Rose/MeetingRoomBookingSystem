using RoomBooking.Domain.Entities;

namespace RoomBooking.Domain.Interfaces;

// Contract for meeting room reads — implemented by MeetingRoomRepository
public interface IMeetingRoomRepository
{
    // Returns all seeded rooms ordered by name
    Task<IReadOnlyList<MeetingRoom>> GetAllAsync(CancellationToken cancellationToken = default);
    // Returns one room by id, or null if not found
    Task<MeetingRoom?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    // Used by BookingService to validate that the selected room exists
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}
