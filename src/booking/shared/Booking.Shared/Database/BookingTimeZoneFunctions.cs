namespace Booking.Shared.Database;

/// <summary>PostgreSQL timezone overloads with matching client behavior for keyset cursors.</summary>
public static class BookingTimeZoneFunctions
{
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
