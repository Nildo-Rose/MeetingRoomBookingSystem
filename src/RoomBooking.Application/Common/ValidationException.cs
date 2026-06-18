namespace RoomBooking.Application.Common;

// Thrown when business or FluentValidation rules fail — middleware returns HTTP 400 with field errors
public class AppValidationException : Exception
{
    // Dictionary of field name → array of error messages
    public IReadOnlyDictionary<string, string[]> Errors { get; }

    public AppValidationException(IDictionary<string, string[]> errors)
        : base("One or more validation errors occurred.")
    {
        Errors = new Dictionary<string, string[]>(errors);
    }

    // Convenience constructor for a single field error
    public AppValidationException(string propertyName, string message)
        : this(new Dictionary<string, string[]> { [propertyName] = new[] { message } })
    {
    }
}
