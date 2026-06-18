using Microsoft.EntityFrameworkCore;
using RoomBooking.Domain.Entities;
using RoomBooking.Domain.Interfaces;
using RoomBooking.Infrastructure.Data;

namespace RoomBooking.Infrastructure.Repositories;

// EF Core implementation of IMeetingRoomRepository
public class MeetingRoomRepository : IMeetingRoomRepository
{
    private readonly BookingDbContext _context;

    public MeetingRoomRepository(BookingDbContext context)
    {
        _context = context;
    }

    // Return all seeded rooms sorted alphabetically (read-only query)
    public async Task<IReadOnlyList<MeetingRoom>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await _context.MeetingRooms
            .OrderBy(r => r.Name)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

    // Return single room by id or null
    public async Task<MeetingRoom?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await _context.MeetingRooms
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

    // Efficient existence check without loading the full entity
    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default) =>
        await _context.MeetingRooms.AnyAsync(r => r.Id == id, cancellationToken);
}
