using Microsoft.EntityFrameworkCore;
using RoomBooking.Domain.Entities;

namespace RoomBooking.Infrastructure.Data;

// EF Core database context — maps C# entities to SQLite tables
public class BookingDbContext : DbContext
{
    // Receives options (connection string) from DI registration in DependencyInjection.cs
    public BookingDbContext(DbContextOptions<BookingDbContext> options) : base(options)
    {
    }

    // Table of seeded meeting rooms
    public DbSet<MeetingRoom> MeetingRooms => Set<MeetingRoom>();
    // Table of user-created bookings
    public DbSet<Booking> Bookings => Set<Booking>();

    // Configure table schema, constraints, seed data, and relationships
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MeetingRoom>(entity =>
        {
            entity.HasKey(r => r.Id);                                    // Primary key
            entity.Property(r => r.Name).IsRequired().HasMaxLength(100); // Required string column
            entity.Property(r => r.Location).IsRequired().HasMaxLength(200);
            // Seed four predefined rooms with fixed Guids (stable across migrations)
            entity.HasData(
                new MeetingRoom { Id = Guid.Parse("11111111-1111-1111-1111-111111111101"), Name = "Boardroom", Capacity = 12, Location = "Level 2 · Executive Wing · Sandton Office", Latitude = -26.10758, Longitude = 28.05672 },
                new MeetingRoom { Id = Guid.Parse("11111111-1111-1111-1111-111111111102"), Name = "Focus Room", Capacity = 4, Location = "Level 1 · Quiet Zone · North Corridor", Latitude = -26.10764, Longitude = 28.05668 },
                new MeetingRoom { Id = Guid.Parse("11111111-1111-1111-1111-111111111103"), Name = "Collaboration Hub", Capacity = 8, Location = "Ground Floor · Innovation Hub · Open Plan", Latitude = -26.10752, Longitude = 28.05678 },
                new MeetingRoom { Id = Guid.Parse("11111111-1111-1111-1111-111111111104"), Name = "Phone Booth", Capacity = 2, Location = "Level 1 · Wellness Corner · Pod 4", Latitude = -26.10770, Longitude = 28.05665 });
        });

        modelBuilder.Entity<Booking>(entity =>
        {
            entity.HasKey(b => b.Id);
            entity.Property(b => b.Title).IsRequired().HasMaxLength(200);
            entity.HasIndex(b => new { b.RoomId, b.StartTime, b.EndTime }); // Speeds up overlap queries
            entity.HasOne(b => b.Room)                   // Each booking belongs to one room
                .WithMany()                              // Room has many bookings (no inverse nav)
                .HasForeignKey(b => b.RoomId)
                .OnDelete(DeleteBehavior.Restrict);      // Prevent deleting rooms that have bookings
        });
    }
}
