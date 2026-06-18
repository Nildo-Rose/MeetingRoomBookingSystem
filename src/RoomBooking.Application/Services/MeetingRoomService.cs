using RoomBooking.Application.DTOs;
using RoomBooking.Application.Interfaces;
using RoomBooking.Domain.Interfaces;

namespace RoomBooking.Application.Services;

// Thin service that reads rooms and maps them to DTOs for the API
public class MeetingRoomService : IMeetingRoomService
{
    private readonly IMeetingRoomRepository _roomRepository;  // Data access abstraction

    public MeetingRoomService(IMeetingRoomRepository roomRepository)
    {
        _roomRepository = roomRepository;  // Injected by DI container
    }

    public async Task<IReadOnlyList<MeetingRoomDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var rooms = await _roomRepository.GetAllAsync(cancellationToken);  // Query all rooms from SQLite
        // Project domain entities to API DTOs (includes location and map coordinates)
        return rooms
            .Select(r => new MeetingRoomDto(r.Id, r.Name, r.Capacity, r.Location, r.Latitude, r.Longitude))
            .ToList();
    }

    public async Task<MeetingRoomDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var room = await _roomRepository.GetByIdAsync(id, cancellationToken);  // Lookup single room
        return room is null ? null : new MeetingRoomDto(room.Id, room.Name, room.Capacity, room.Location, room.Latitude, room.Longitude);
    }
}
