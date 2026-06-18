using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace RoomBooking.Api.Serialization;

// Custom JSON converter so DateTime is stored/displayed as office wall-clock time (no UTC Z suffix)
public class LocalDateTimeConverter : JsonConverter<DateTime>
{
    private const string Format = "yyyy-MM-dd'T'HH:mm:ss";

    // Called when deserializing JSON request bodies into C# DateTime
    public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var value = reader.GetString()
            ?? throw new JsonException("Expected a date/time string.");

        if (DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out var result))
        {
            return DateTime.SpecifyKind(result, DateTimeKind.Unspecified);
        }

        throw new JsonException($"Unable to parse date/time value '{value}'.");
    }

    // Called when serializing C# DateTime to JSON responses
    public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString(Format, CultureInfo.InvariantCulture));
    }
}
