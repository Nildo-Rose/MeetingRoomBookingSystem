using RoomBooking.Application.Interfaces;

namespace RoomBooking.Api.Services;

// Background worker that removes expired bookings even when no client is connected
public class ExpiredBookingCleanupService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;

    public ExpiredBookingCleanupService(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(30));

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            using var scope = _scopeFactory.CreateScope();
            var bookingService = scope.ServiceProvider.GetRequiredService<IBookingService>();
            await bookingService.PurgeExpiredBookingsAsync(stoppingToken);
        }
    }
}
