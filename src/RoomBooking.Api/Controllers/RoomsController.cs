using Microsoft.AspNetCore.Mvc;
using RoomBooking.Application.Interfaces;

namespace RoomBooking.Api.Controllers;

[ApiController]
[Route("api/[controller]")]   // Base route: /api/rooms
public class RoomsController : ControllerBase
{
    private readonly IMeetingRoomService _roomService;

    public RoomsController(IMeetingRoomService roomService)
    {
        _roomService = roomService;
    }

    // GET /api/rooms — returns all seeded meeting rooms
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var rooms = await _roomService.GetAllAsync(cancellationToken);
        return Ok(rooms);
    }

    // GET /api/rooms/{id}
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var room = await _roomService.GetByIdAsync(id, cancellationToken);
        if (room is null)
        {
            return NotFound(new { message = $"Room with id '{id}' was not found." });
        }

        return Ok(room);
    }
}
