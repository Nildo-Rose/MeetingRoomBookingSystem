// FluentValidation IValidator interface
using FluentValidation;
// IServiceCollection for dependency injection
using Microsoft.Extensions.DependencyInjection;
// Request/response models passed to the API
using RoomBooking.Application.DTOs;
// Service interfaces consumed by controllers
using RoomBooking.Application.Interfaces;
// Business logic service implementations
using RoomBooking.Application.Services;
// Input validation rule classes
using RoomBooking.Application.Validators;

namespace RoomBooking.Application;

// Registers all application-layer services and validators
public static class DependencyInjection
{
    // Called from Program.cs during startup
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Booking CRUD and business rules
        services.AddScoped<IBookingService, BookingService>();
        // Read-only room queries
        services.AddScoped<IMeetingRoomService, MeetingRoomService>();
        // Validator injected into BookingService for create requests
        services.AddScoped<IValidator<CreateBookingRequest>, CreateBookingRequestValidator>();
        // Validator injected into BookingService for update requests
        services.AddScoped<IValidator<UpdateBookingRequest>, UpdateBookingRequestValidator>();

        return services;
    }
}
