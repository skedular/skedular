namespace Booking.Shared.Database;

/// <summary>PostgreSQL timezone overloads with matching client behavior for keyset cursors.</summary>
public static class BookingTimeZoneFunctions
{
    /// <summary>Checks that a location has a usable zone and unambiguous wall times.</summary>
    public static bool Matches(string? timeZoneId, DateTimeOffset from, DateTimeOffset until, DateTimeOffset now, bool upcoming)
    {
        if (string.IsNullOrEmpty(timeZoneId))
        {
            return false;
        }

        TimeZoneInfo zone;
        try
        {
            zone = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
        }
        catch (TimeZoneNotFoundException)
        {
            return false;
        }
        catch (InvalidTimeZoneException)
        {
            return false;
        }

        var localNow = TimeZoneInfo.ConvertTime(now, zone).DateTime;
        var localFrom = DateTime.SpecifyKind(from.DateTime, DateTimeKind.Unspecified);
        var localUntil = DateTime.SpecifyKind(until.DateTime, DateTimeKind.Unspecified);
        return IsUnambiguous(localNow) && IsUnambiguous(localFrom) && IsUnambiguous(localUntil) &&
               (!upcoming || localUntil > localNow);

        bool IsUnambiguous(DateTime value)
        {
            return !zone.IsInvalidTime(value) && !zone.IsAmbiguousTime(value);
        }
    }

    public static DateTimeOffset ToInstant(string timeZoneId, DateTime localTime)
    {
        var zone = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
        var wallTime = DateTime.SpecifyKind(localTime, DateTimeKind.Unspecified);
        // Invalid local times have no instant; this value is only used to detect
        // the failed round trip and exclude them from instant ordering.
        if (zone.IsInvalidTime(wallTime))
        {
            return new DateTimeOffset(wallTime, zone.BaseUtcOffset).ToUniversalTime();
        }

        return new DateTimeOffset(TimeZoneInfo.ConvertTimeToUtc(wallTime, zone));
    }

    public static DateTime ToLocal(string timeZoneId, DateTimeOffset instant) =>
        TimeZoneInfo.ConvertTime(instant, TimeZoneInfo.FindSystemTimeZoneById(timeZoneId)).DateTime;
}
