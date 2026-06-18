using RoomBooking.Application.DTOs;

namespace RoomBooking.Application.Interfaces;

// Application-layer contract for booking CRUD and cancellation
public interface IBookingService
{
    // Returns active bookings, optionally filtered by room and date range
    Task<IReadOnlyList<BookingDto>> GetAllAsync(
        Guid? roomId = null,
        DateTime? from = null,
        DateTime? to = null,
        CancellationToken cancellationToken = default);

    // Returns one booking or throws if not found
    Task<BookingDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    // Validates request, checks room exists and no overlap, then persists
    Task<BookingDto> CreateAsync(CreateBookingRequest request, CancellationToken cancellationToken = default);

    // Validates request, checks overlap excluding this booking, then updates
    Task<BookingDto> UpdateAsync(Guid id, UpdateBookingRequest request, CancellationToken cancellationToken = default);

    // Soft-deletes booking by setting IsCancelled = true
    Task CancelAsync(Guid id, CancellationToken cancellationToken = default);

    // Hard-deletes a booking once its end time has passed
    Task ExpireAsync(Guid id, CancellationToken cancellationToken = default);

    // Hard-deletes all bookings whose end time has passed; returns count removed
    Task<int> PurgeExpiredBookingsAsync(CancellationToken cancellationToken = default);
}
