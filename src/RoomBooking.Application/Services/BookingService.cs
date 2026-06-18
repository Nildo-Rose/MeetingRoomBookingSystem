using FluentValidation;
using RoomBooking.Application.Common;
using RoomBooking.Application.DTOs;
using RoomBooking.Application.Interfaces;
using RoomBooking.Domain.Entities;
using RoomBooking.Domain.Interfaces;

namespace RoomBooking.Application.Services;

// Orchestrates booking business rules — no direct database or HTTP code here
public class BookingService : IBookingService
{
    // Injected repository for booking data access
    private readonly IBookingRepository _bookingRepository;
    // Injected repository for room existence checks
    private readonly IMeetingRoomRepository _roomRepository;
    // FluentValidation rules for POST /api/bookings
    private readonly IValidator<CreateBookingRequest> _createValidator;
    // FluentValidation rules for PUT /api/bookings/{id}
    private readonly IValidator<UpdateBookingRequest> _updateValidator;

    // Constructor — dependencies supplied by DI container
    public BookingService(
        IBookingRepository bookingRepository,
        IMeetingRoomRepository roomRepository,
        IValidator<CreateBookingRequest> createValidator,
        IValidator<UpdateBookingRequest> updateValidator)
    {
        _bookingRepository = bookingRepository;
        _roomRepository = roomRepository;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    public async Task<IReadOnlyList<BookingDto>> GetAllAsync(
        Guid? roomId = null,
        DateTime? from = null,
        DateTime? to = null,
        CancellationToken cancellationToken = default)
    {
        // Remove past bookings so the queue only shows current and upcoming meetings
        await _bookingRepository.DeleteExpiredAsync(DateTime.Now, cancellationToken);

        // Query database via repository with optional filters
        var bookings = await _bookingRepository.GetAllAsync(roomId, from, to, cancellationToken);
        // Convert domain entities to API-friendly DTOs
        return bookings.Select(MapToDto).ToList();
    }

    public async Task<BookingDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        // Look up booking including room details
        var booking = await _bookingRepository.GetByIdAsync(id, cancellationToken);
        if (booking is null)
        {
            // Middleware converts this to HTTP 404
            throw new NotFoundException($"Booking with id '{id}' was not found.");
        }

        return MapToDto(booking);
    }

    public async Task<BookingDto> CreateAsync(CreateBookingRequest request, CancellationToken cancellationToken = default)
    {
        // Step 1: Validate required fields and start < end
        await ValidateAsync(_createValidator, request, cancellationToken);
        // Step 2: Ensure the room id exists in the database
        await EnsureRoomExistsAsync(request.RoomId, cancellationToken);
        // Step 3: Ensure no other active booking overlaps this time slot
        await EnsureNoOverlapAsync(request.RoomId, request.StartTime, request.EndTime, null, cancellationToken);

        // Build new domain entity from the request
        var booking = new Booking
        {
            Id = Guid.NewGuid(),              // Generate new unique id
            RoomId = request.RoomId,          // Link to selected room
            Title = request.Title.Trim(),     // Trim whitespace from title
            StartTime = request.StartTime,    // Store start as provided
            EndTime = request.EndTime,        // Store end as provided
            IsCancelled = false               // New bookings are active
        };

        // Stage insert and commit to SQLite
        await _bookingRepository.AddAsync(booking, cancellationToken);
        await _bookingRepository.SaveChangesAsync(cancellationToken);

        // Re-load with room navigation property for the response DTO
        var created = await _bookingRepository.GetByIdAsync(booking.Id, cancellationToken);
        return MapToDto(created!);
    }

    public async Task<BookingDto> UpdateAsync(Guid id, UpdateBookingRequest request, CancellationToken cancellationToken = default)
    {
        // Validate the incoming update payload
        await ValidateAsync(_updateValidator, request, cancellationToken);

        // Load existing booking or fail with 404
        var booking = await _bookingRepository.GetByIdAsync(id, cancellationToken);
        if (booking is null)
        {
            throw new NotFoundException($"Booking with id '{id}' was not found.");
        }

        // Prevent editing a cancelled booking
        if (booking.IsCancelled)
        {
            throw new AppValidationException("Booking", "Cancelled bookings cannot be edited.");
        }

        // Re-validate room and overlap, excluding this booking's own id
        await EnsureRoomExistsAsync(request.RoomId, cancellationToken);
        await EnsureNoOverlapAsync(request.RoomId, request.StartTime, request.EndTime, id, cancellationToken);

        // Apply changes to the tracked entity
        booking.RoomId = request.RoomId;
        booking.Title = request.Title.Trim();
        booking.StartTime = request.StartTime;
        booking.EndTime = request.EndTime;

        // Persist changes
        await _bookingRepository.UpdateAsync(booking, cancellationToken);
        await _bookingRepository.SaveChangesAsync(cancellationToken);

        // Return updated booking with room details
        var updated = await _bookingRepository.GetByIdAsync(id, cancellationToken);
        return MapToDto(updated!);
    }

    public async Task CancelAsync(Guid id, CancellationToken cancellationToken = default)
    {
        // Load booking or return 404
        var booking = await _bookingRepository.GetByIdAsync(id, cancellationToken);
        if (booking is null)
        {
            throw new NotFoundException($"Booking with id '{id}' was not found.");
        }

        // Prevent double-cancellation
        if (booking.IsCancelled)
        {
            throw new AppValidationException("Booking", "This booking has already been cancelled.");
        }

        // Soft delete — mark as cancelled instead of removing the row
        booking.IsCancelled = true;
        await _bookingRepository.UpdateAsync(booking, cancellationToken);
        await _bookingRepository.SaveChangesAsync(cancellationToken);
    }

    public async Task ExpireAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var booking = await _bookingRepository.GetByIdAsync(id, cancellationToken);
        if (booking is null)
        {
            throw new NotFoundException($"Booking with id '{id}' was not found.");
        }

        if (booking.EndTime > DateTime.Now)
        {
            throw new AppValidationException("Booking", "This booking has not expired yet.");
        }

        await _bookingRepository.DeleteAsync(id, cancellationToken);
    }

    public Task<int> PurgeExpiredBookingsAsync(CancellationToken cancellationToken = default) =>
        _bookingRepository.DeleteExpiredAsync(DateTime.Now, cancellationToken);

    // Maps domain Booking + related Room to a flat DTO for JSON responses
    private static BookingDto MapToDto(Booking booking) =>
        new(
            booking.Id,
            booking.RoomId,
            booking.Room?.Name ?? string.Empty,
            booking.Room?.Location ?? string.Empty,
            booking.Room?.Latitude ?? 0,
            booking.Room?.Longitude ?? 0,
            booking.Title,
            booking.StartTime,
            booking.EndTime,
            booking.IsCancelled);

    // Runs FluentValidation and throws AppValidationException with field errors
    private static async Task ValidateAsync<T>(IValidator<T> validator, T request, CancellationToken cancellationToken)
    {
        var result = await validator.ValidateAsync(request, cancellationToken);
        if (!result.IsValid)
        {
            // Group errors by property name for structured API response
            var errors = result.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());

            throw new AppValidationException(errors);
        }
    }

    // Business rule: room must exist before a booking can be created or moved
    private async Task EnsureRoomExistsAsync(Guid roomId, CancellationToken cancellationToken)
    {
        if (!await _roomRepository.ExistsAsync(roomId, cancellationToken))
        {
            throw new AppValidationException("RoomId", "The selected room does not exist.");
        }
    }

    // Business rule: no two active bookings may overlap in the same room
    private async Task EnsureNoOverlapAsync(
        Guid roomId,
        DateTime startTime,
        DateTime endTime,
        Guid? excludeBookingId,
        CancellationToken cancellationToken)
    {
        if (await _bookingRepository.HasOverlapAsync(roomId, startTime, endTime, excludeBookingId, cancellationToken))
        {
            throw new AppValidationException("TimeSlot", "The room is already booked for the selected time period.");
        }
    }
}
