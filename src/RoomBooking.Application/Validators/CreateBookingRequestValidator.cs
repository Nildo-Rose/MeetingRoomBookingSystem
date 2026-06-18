using FluentValidation;
using RoomBooking.Application.DTOs;

namespace RoomBooking.Application.Validators;

// FluentValidation rules applied when creating a new booking
public class CreateBookingRequestValidator : AbstractValidator<CreateBookingRequest>
{
    public CreateBookingRequestValidator()
    {
        // RoomId must be a non-empty Guid
        RuleFor(x => x.RoomId)
            .NotEmpty()
            .WithMessage("A room must be selected.");

        // Title is required and capped at 200 characters
        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Title is required.")
            .MaximumLength(200)
            .WithMessage("Title must not exceed 200 characters.");

        RuleFor(x => x.StartTime)
            .NotEmpty()
            .WithMessage("Start time is required.");

        RuleFor(x => x.EndTime)
            .NotEmpty()
            .WithMessage("End time is required.");

        // Cross-field rule: start must be strictly before end
        RuleFor(x => x)
            .Must(x => x.StartTime < x.EndTime)
            .WithMessage("Start time must be before end time.")
            .WithName("StartTime");  // Error attributed to StartTime field
    }
}
