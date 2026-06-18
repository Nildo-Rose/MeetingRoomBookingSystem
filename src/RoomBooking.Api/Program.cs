using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using RoomBooking.Api.Middleware;
using RoomBooking.Api.Serialization;
using RoomBooking.Api.Services;
using RoomBooking.Application;
using RoomBooking.Infrastructure;
using RoomBooking.Infrastructure.Data;

// Create the ASP.NET Core application builder from command-line args and config files
var builder = WebApplication.CreateBuilder(args);

// Register MVC controllers and configure JSON serialization for the API
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase; // roomName not RoomName
        options.JsonSerializerOptions.Converters.Add(new LocalDateTimeConverter());      // Wall-clock dates
    });
// Required for Swagger/OpenAPI document generation
builder.Services.AddEndpointsApiExplorer();
// Register Swagger UI at /swagger
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new() { Title = "Room Booking API", Version = "v1" });
});

// Resolve SQLite path relative to the API project so we always use one database file
var dbPath = Path.Combine(builder.Environment.ContentRootPath, "roombooking.db");
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") is { } configured
    && configured.Contains('=')
    ? configured
    : $"Data Source={dbPath}";
if (connectionString.Equals("Data Source=roombooking.db", StringComparison.OrdinalIgnoreCase))
{
    connectionString = $"Data Source={dbPath}";
}

// Register application services (BookingService, validators, etc.)
builder.Services.AddApplication();
// Register infrastructure (DbContext, repositories)
builder.Services.AddInfrastructure(connectionString);
// Periodically purge bookings whose end time has passed
builder.Services.AddHostedService<ExpiredBookingCleanupService>();

// Allow the Vue dev server on any localhost port (5173, 5174, etc.)
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy.SetIsOriginAllowed(origin =>
        {
            if (!Uri.TryCreate(origin, UriKind.Absolute, out var uri))
            {
                return false;
            }

            return uri.Host is "localhost" or "127.0.0.1";
        })
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// Build the middleware pipeline
var app = builder.Build();

// Apply any pending EF Core migrations on startup (creates/updates SQLite schema)
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<BookingDbContext>();
    dbContext.Database.Migrate();
}

// Global exception handler — converts exceptions to JSON problem responses
app.UseMiddleware<ExceptionHandlingMiddleware>();

// Enable Swagger only in Development environment
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Apply CORS policy before controllers handle requests
app.UseCors("Frontend");
// Map attribute-routed controllers (RoomsController, BookingsController)
app.MapControllers();

// Start listening for HTTP requests
app.Run();
