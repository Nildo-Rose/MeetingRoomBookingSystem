// EF Core extension methods for configuring SQLite
using Microsoft.EntityFrameworkCore;
// IServiceCollection for registering services in DI container
using Microsoft.Extensions.DependencyInjection;
// Repository interfaces defined in the domain layer
using RoomBooking.Domain.Interfaces;
// DbContext that maps entities to database tables
using RoomBooking.Infrastructure.Data;
// Concrete repository implementations
using RoomBooking.Infrastructure.Repositories;

namespace RoomBooking.Infrastructure;

// Static class that registers all infrastructure services
public static class DependencyInjection
{
    // Extension method called from Program.cs to wire up persistence
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        // Register BookingDbContext with SQLite using the connection string from appsettings
        services.AddDbContext<BookingDbContext>(options =>
            options.UseSqlite(connectionString));

        // Register room repository — scoped = one instance per HTTP request
        services.AddScoped<IMeetingRoomRepository, MeetingRoomRepository>();
        // Register booking repository — scoped = one instance per HTTP request
        services.AddScoped<IBookingRepository, BookingRepository>();

        // Return services so callers can chain further registrations
        return services;
    }
}
