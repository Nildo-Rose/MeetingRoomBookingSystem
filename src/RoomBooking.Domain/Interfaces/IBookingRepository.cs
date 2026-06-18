using RoomBooking.Domain.Entities;

namespace RoomBooking.Domain.Interfaces;

// Contract for booking persistence — implemented by BookingRepository in Infrastructure
public interface IBookingRepository
{
    // Returns active (non-cancelled) bookings, optionally filtered by room and date range
    Task<IReadOnlyList<Booking>> GetAllAsync(
        Guid? roomId = null,
        DateTime? from = null,
        DateTime? to = null,
        CancellationToken cancellationToken = default);

    // Returns a single booking by id, including room navigation property
    Task<Booking?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    // Returns true if another active booking overlaps the given time slot
    Task<bool> HasOverlapAsync(
        Guid roomId,
        DateTime startTime,
        DateTime endTime,
        Guid? excludeBookingId = null,
        CancellationToken cancellationToken = default);

    // Stages a new booking entity for insert
    Task AddAsync(Booking booking, CancellationToken cancellationToken = default);
    // Marks an existing booking entity as modified
    Task UpdateAsync(Booking booking, CancellationToken cancellationToken = default);
    // Commits pending changes to the database
    Task SaveChangesAsync(CancellationToken cancellationToken = default);

    // Permanently removes a booking row by id
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);

    // Permanently removes all active bookings whose end time has passed
    Task<int> DeleteExpiredAsync(DateTime asOf, CancellationToken cancellationToken = default);
}
