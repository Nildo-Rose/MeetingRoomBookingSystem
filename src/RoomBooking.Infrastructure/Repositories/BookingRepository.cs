using Microsoft.EntityFrameworkCore;
using RoomBooking.Domain.Entities;
using RoomBooking.Domain.Interfaces;
using RoomBooking.Infrastructure.Data;

namespace RoomBooking.Infrastructure.Repositories;

// EF Core implementation of IBookingRepository
public class BookingRepository : IBookingRepository
{
    // Injected database context (scoped per HTTP request)
    private readonly BookingDbContext _context;

    public BookingRepository(BookingDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Booking>> GetAllAsync(
        Guid? roomId = null,
        DateTime? from = null,
        DateTime? to = null,
        CancellationToken cancellationToken = default)
    {
        // Start query with room join; exclude cancelled bookings
        var query = _context.Bookings
            .Include(b => b.Room)           // Eager-load room name/location for DTO mapping
            .Where(b => !b.IsCancelled)     // Soft-deleted bookings are hidden
            .AsQueryable();

        // Optional filter: only bookings for a specific room
        if (roomId.HasValue)
        {
            query = query.Where(b => b.RoomId == roomId.Value);
        }

        // Optional filter: bookings ending after this date
        if (from.HasValue)
        {
            query = query.Where(b => b.EndTime > from.Value);
        }

        // Optional filter: bookings starting before this date
        if (to.HasValue)
        {
            query = query.Where(b => b.StartTime < to.Value);
        }

        // Return sorted list without tracking (read-only, better performance)
        return await query
            .OrderBy(b => b.StartTime)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<Booking?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await _context.Bookings
            .Include(b => b.Room)                           // Include room for response DTO
            .FirstOrDefaultAsync(b => b.Id == id, cancellationToken);

    public async Task<bool> HasOverlapAsync(
        Guid roomId,
        DateTime startTime,
        DateTime endTime,
        Guid? excludeBookingId = null,
        CancellationToken cancellationToken = default)
    {
        // Base query: same room, active bookings only
        var query = _context.Bookings
            .Where(b => b.RoomId == roomId)
            .Where(b => !b.IsCancelled)
            // Standard interval overlap: newStart < existingEnd AND existingStart < newEnd
            .Where(b => b.StartTime < endTime && startTime < b.EndTime);

        // When editing, ignore the booking being updated (avoid self-conflict)
        if (excludeBookingId.HasValue)
        {
            query = query.Where(b => b.Id != excludeBookingId.Value);
        }

        // True if any conflicting row exists
        return await query.AnyAsync(cancellationToken);
    }

    public async Task AddAsync(Booking booking, CancellationToken cancellationToken = default) =>
        await _context.Bookings.AddAsync(booking, cancellationToken);

    public Task UpdateAsync(Booking booking, CancellationToken cancellationToken = default)
    {
        _context.Bookings.Update(booking);  // Mark entity as modified for SaveChanges
        return Task.CompletedTask;
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        await _context.SaveChangesAsync(cancellationToken);

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var booking = await _context.Bookings.FindAsync(new object[] { id }, cancellationToken);
        if (booking is null)
        {
            return false;
        }

        _context.Bookings.Remove(booking);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<int> DeleteExpiredAsync(DateTime asOf, CancellationToken cancellationToken = default)
    {
        var expired = await _context.Bookings
            .Where(b => !b.IsCancelled && b.EndTime <= asOf)
            .ToListAsync(cancellationToken);

        if (expired.Count == 0)
        {
            return 0;
        }

        _context.Bookings.RemoveRange(expired);
        await _context.SaveChangesAsync(cancellationToken);
        return expired.Count;
    }
}
