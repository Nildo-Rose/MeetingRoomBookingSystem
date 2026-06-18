using FluentAssertions;
using FluentValidation;
using Moq;
using RoomBooking.Application.Common;
using RoomBooking.Application.DTOs;
using RoomBooking.Application.Services;
using RoomBooking.Application.Validators;
using RoomBooking.Domain.Entities;
using RoomBooking.Domain.Interfaces;

namespace RoomBooking.Application.Tests;

// Unit tests for BookingService — repositories are mocked with Moq
public class BookingServiceTests
{
    private readonly Mock<IBookingRepository> _bookingRepository = new();       // Fake booking DB
    private readonly Mock<IMeetingRoomRepository> _roomRepository = new();      // Fake room DB
    private readonly IValidator<CreateBookingRequest> _createValidator = new CreateBookingRequestValidator();
    private readonly IValidator<UpdateBookingRequest> _updateValidator = new UpdateBookingRequestValidator();

    private readonly Guid _roomId = Guid.Parse("11111111-1111-1111-1111-111111111101");
    private readonly DateTime _start = new(2026, 6, 17, 10, 0, 0, DateTimeKind.Utc);
    private readonly DateTime _end = new(2026, 6, 17, 11, 0, 0, DateTimeKind.Utc);

    // Builds service under test with mocked dependencies
    private BookingService CreateService() =>
        new(_bookingRepository.Object, _roomRepository.Object, _createValidator, _updateValidator);

    // Happy path: valid room, no overlap → booking is saved
    [Fact]
    public async Task CreateAsync_WithValidRequest_CreatesBooking()
    {
        var request = new CreateBookingRequest(_roomId, "Team Sync", _start, _end);

        _roomRepository.Setup(r => r.ExistsAsync(_roomId, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _bookingRepository.Setup(r => r.HasOverlapAsync(_roomId, _start, _end, null, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        _bookingRepository.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Guid id, CancellationToken _) => new Booking
            {
                Id = id,
                RoomId = _roomId,
                Title = request.Title,
                StartTime = request.StartTime,
                EndTime = request.EndTime,
                Room = new MeetingRoom { Id = _roomId, Name = "Boardroom", Capacity = 12 }
            });

        var service = CreateService();
        var result = await service.CreateAsync(request);

        result.Title.Should().Be("Team Sync");
        result.RoomName.Should().Be("Boardroom");
        _bookingRepository.Verify(r => r.AddAsync(It.IsAny<Booking>(), It.IsAny<CancellationToken>()), Times.Once);
        _bookingRepository.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    // End before start → FluentValidation rejects with StartTime error
    [Fact]
    public async Task CreateAsync_WithInvalidTimeRange_ThrowsValidationException()
    {
        var request = new CreateBookingRequest(_roomId, "Team Sync", _end, _start);
        var service = CreateService();

        var act = () => service.CreateAsync(request);

        await act.Should().ThrowAsync<AppValidationException>()
            .Where(ex => ex.Errors.ContainsKey("StartTime"));
    }

    // Room id not in database → RoomId validation error
    [Fact]
    public async Task CreateAsync_WithNonExistentRoom_ThrowsValidationException()
    {
        var request = new CreateBookingRequest(_roomId, "Team Sync", _start, _end);

        _roomRepository.Setup(r => r.ExistsAsync(_roomId, It.IsAny<CancellationToken>())).ReturnsAsync(false);

        var service = CreateService();
        var act = () => service.CreateAsync(request);

        await act.Should().ThrowAsync<AppValidationException>()
            .Where(ex => ex.Errors["RoomId"].Contains("The selected room does not exist."));
    }

    // Another booking occupies the slot → TimeSlot conflict error
    [Fact]
    public async Task CreateAsync_WithOverlappingBooking_ThrowsValidationException()
    {
        var request = new CreateBookingRequest(_roomId, "Team Sync", _start, _end);

        _roomRepository.Setup(r => r.ExistsAsync(_roomId, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _bookingRepository.Setup(r => r.HasOverlapAsync(_roomId, _start, _end, null, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var service = CreateService();
        var act = () => service.CreateAsync(request);

        await act.Should().ThrowAsync<AppValidationException>()
            .Where(ex => ex.Errors["TimeSlot"].Contains("The room is already booked for the selected time period."));
    }

    // Happy path: existing booking updated when no overlap
    [Fact]
    public async Task UpdateAsync_WithValidRequest_UpdatesBooking()
    {
        var bookingId = Guid.NewGuid();
        var existing = new Booking
        {
            Id = bookingId,
            RoomId = _roomId,
            Title = "Old Title",
            StartTime = _start,
            EndTime = _end,
            Room = new MeetingRoom { Id = _roomId, Name = "Boardroom", Capacity = 12 }
        };

        var request = new UpdateBookingRequest(_roomId, "Updated Title", _start.AddHours(1), _end.AddHours(1));

        _bookingRepository.Setup(r => r.GetByIdAsync(bookingId, It.IsAny<CancellationToken>())).ReturnsAsync(existing);
        _roomRepository.Setup(r => r.ExistsAsync(_roomId, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _bookingRepository.Setup(r => r.HasOverlapAsync(_roomId, request.StartTime, request.EndTime, bookingId, It.IsAny<CancellationToken>())).ReturnsAsync(false);

        var service = CreateService();
        var result = await service.UpdateAsync(bookingId, request);

        result.Title.Should().Be("Updated Title");
        _bookingRepository.Verify(r => r.UpdateAsync(existing, It.IsAny<CancellationToken>()), Times.Once);
        _bookingRepository.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    // Update would overlap another booking → TimeSlot error
    [Fact]
    public async Task UpdateAsync_WithOverlap_ThrowsValidationException()
    {
        var bookingId = Guid.NewGuid();
        var existing = new Booking
        {
            Id = bookingId,
            RoomId = _roomId,
            Title = "Old Title",
            StartTime = _start,
            EndTime = _end
        };

        var request = new UpdateBookingRequest(_roomId, "Updated Title", _start, _end);

        _bookingRepository.Setup(r => r.GetByIdAsync(bookingId, It.IsAny<CancellationToken>())).ReturnsAsync(existing);
        _roomRepository.Setup(r => r.ExistsAsync(_roomId, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _bookingRepository.Setup(r => r.HasOverlapAsync(_roomId, request.StartTime, request.EndTime, bookingId, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var service = CreateService();
        var act = () => service.UpdateAsync(bookingId, request);

        await act.Should().ThrowAsync<AppValidationException>()
            .Where(ex => ex.Errors["TimeSlot"].Contains("The room is already booked for the selected time period."));
    }

    // Sets IsCancelled = true and persists the change
    [Fact]
    public async Task CancelAsync_WithExistingBooking_CancelsBooking()
    {
        var bookingId = Guid.NewGuid();
        var existing = new Booking
        {
            Id = bookingId,
            RoomId = _roomId,
            Title = "Team Sync",
            StartTime = _start,
            EndTime = _end
        };

        _bookingRepository.Setup(r => r.GetByIdAsync(bookingId, It.IsAny<CancellationToken>())).ReturnsAsync(existing);

        var service = CreateService();
        await service.CancelAsync(bookingId);

        existing.IsCancelled.Should().BeTrue();
        _bookingRepository.Verify(r => r.UpdateAsync(existing, It.IsAny<CancellationToken>()), Times.Once);
        _bookingRepository.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    // Unknown booking id → NotFoundException
    [Fact]
    public async Task CancelAsync_WithMissingBooking_ThrowsNotFoundException()
    {
        var bookingId = Guid.NewGuid();
        _bookingRepository.Setup(r => r.GetByIdAsync(bookingId, It.IsAny<CancellationToken>())).ReturnsAsync((Booking?)null);

        var service = CreateService();
        var act = () => service.CancelAsync(bookingId);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    // Double-cancel is rejected with Booking validation error
    [Fact]
    public async Task CancelAsync_WithAlreadyCancelledBooking_ThrowsValidationException()
    {
        var bookingId = Guid.NewGuid();
        var existing = new Booking
        {
            Id = bookingId,
            RoomId = _roomId,
            Title = "Team Sync",
            StartTime = _start,
            EndTime = _end,
            IsCancelled = true
        };

        _bookingRepository.Setup(r => r.GetByIdAsync(bookingId, It.IsAny<CancellationToken>())).ReturnsAsync(existing);

        var service = CreateService();
        var act = () => service.CancelAsync(bookingId);

        await act.Should().ThrowAsync<AppValidationException>()
            .Where(ex => ex.Errors["Booking"].Contains("This booking has already been cancelled."));
    }

    // Past end time → booking is permanently removed
    [Fact]
    public async Task ExpireAsync_WithExpiredBooking_DeletesBooking()
    {
        var bookingId = Guid.NewGuid();
        var existing = new Booking
        {
            Id = bookingId,
            RoomId = _roomId,
            Title = "Team Sync",
            StartTime = _start.AddHours(-2),
            EndTime = _start.AddHours(-1),
        };

        _bookingRepository.Setup(r => r.GetByIdAsync(bookingId, It.IsAny<CancellationToken>())).ReturnsAsync(existing);
        _bookingRepository.Setup(r => r.DeleteAsync(bookingId, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var service = CreateService();
        await service.ExpireAsync(bookingId);

        _bookingRepository.Verify(r => r.DeleteAsync(bookingId, It.IsAny<CancellationToken>()), Times.Once);
    }

    // Future end time → cannot expire early
    [Fact]
    public async Task ExpireAsync_WithActiveBooking_ThrowsValidationException()
    {
        var bookingId = Guid.NewGuid();
        var futureStart = DateTime.Now.AddHours(1);
        var futureEnd = DateTime.Now.AddHours(2);
        var existing = new Booking
        {
            Id = bookingId,
            RoomId = _roomId,
            Title = "Team Sync",
            StartTime = futureStart,
            EndTime = futureEnd,
        };

        _bookingRepository.Setup(r => r.GetByIdAsync(bookingId, It.IsAny<CancellationToken>())).ReturnsAsync(existing);

        var service = CreateService();
        var act = () => service.ExpireAsync(bookingId);

        await act.Should().ThrowAsync<AppValidationException>()
            .Where(ex => ex.Errors["Booking"].Contains("This booking has not expired yet."));
    }

    // Listing bookings purges expired rows first
    [Fact]
    public async Task GetAllAsync_PurgesExpiredBookingsBeforeQuery()
    {
        _bookingRepository.Setup(r => r.DeleteExpiredAsync(It.IsAny<DateTime>(), It.IsAny<CancellationToken>())).ReturnsAsync(2);
        _bookingRepository.Setup(r => r.GetAllAsync(null, null, null, It.IsAny<CancellationToken>())).ReturnsAsync(Array.Empty<Booking>());

        var service = CreateService();
        await service.GetAllAsync();

        _bookingRepository.Verify(r => r.DeleteExpiredAsync(It.IsAny<DateTime>(), It.IsAny<CancellationToken>()), Times.Once);
    }
}
