using System.Linq.Expressions;
using Booking.Shared.Database;
using BookingEntity = Booking.Shared.Database.Entities.Booking;

namespace Booking.Shared.Repositories;

/// <summary>Filters wall-clock bookings using their single shared location time zone.</summary>
public static class BookingLocationTimeZoneFilter
{
    public static (Expression<Func<BookingEntity, bool>> Upcoming, Expression<Func<BookingEntity, bool>> Unresolved) Build(DateTimeOffset now)
    {
        Expression<Func<BookingEntity, bool>> upcoming = booking =>
            booking.InvolvedLocations.Select(location => location.Timezone).Distinct().Count() == 1 &&
            BookingTimeZoneFunctions.Matches(
                booking.InvolvedLocations.Select(location => location.Timezone).FirstOrDefault(),
                booking.From, booking.Until, now, true);

        Expression<Func<BookingEntity, bool>> unresolved = booking =>
            booking.InvolvedLocations.Select(location => location.Timezone).Distinct().Count() != 1 ||
            !BookingTimeZoneFunctions.Matches(
                booking.InvolvedLocations.Select(location => location.Timezone).FirstOrDefault(),
                booking.From, booking.Until, now, false);

        return (upcoming, unresolved);
    }
}
