namespace RoomBooking.Application.Common;

// Thrown when a booking id is not found — middleware returns HTTP 404
public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message)
    {
    }
}
