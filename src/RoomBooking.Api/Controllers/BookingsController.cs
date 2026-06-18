using Microsoft.AspNetCore.Mvc;
using RoomBooking.Application.DTOs;
using RoomBooking.Application.Interfaces;

namespace RoomBooking.Api.Controllers;

[ApiController]                    // Enables automatic model validation and binding
[Route("api/[controller]")]        // Base route: /api/bookings
public class BookingsController : ControllerBase
{
    private readonly IBookingService _bookingService;

    // DI injects the application service (not the repository directly)
    public BookingsController(IBookingService bookingService)
    {
        _bookingService = bookingService;
    }

    // GET /api/bookings?roomId=&from=&to=
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] Guid? roomId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        CancellationToken cancellationToken)
    {
        var bookings = await _bookingService.GetAllAsync(roomId, from, to, cancellationToken);
        return Ok(bookings);  // 200 with JSON array
    }

    // GET /api/bookings/{id}
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var booking = await _bookingService.GetByIdAsync(id, cancellationToken);
        return Ok(booking);
    }

    // POST /api/bookings — body: CreateBookingRequest JSON
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateBookingRequest request, CancellationToken cancellationToken)
    {
        var booking = await _bookingService.CreateAsync(request, cancellationToken);
        // 201 Created with Location header pointing to GET by id
        return CreatedAtAction(nameof(GetById), new { id = booking.Id }, booking);
    }

    // PUT /api/bookings/{id} — body: UpdateBookingRequest JSON
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateBookingRequest request, CancellationToken cancellationToken)
    {
        var booking = await _bookingService.UpdateAsync(id, request, cancellationToken);
        return Ok(booking);  // 200 with updated booking
    }

    // DELETE /api/bookings/{id} — soft-deletes (cancels) the booking
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken)
    {
        await _bookingService.CancelAsync(id, cancellationToken);
        return NoContent();  // 204 — success with no response body
    }

    // POST /api/bookings/{id}/expire — hard-deletes the booking after its end time
    [HttpPost("{id:guid}/expire")]
    public async Task<IActionResult> Expire(Guid id, CancellationToken cancellationToken)
    {
        await _bookingService.ExpireAsync(id, cancellationToken);
        return NoContent();
    }
}
