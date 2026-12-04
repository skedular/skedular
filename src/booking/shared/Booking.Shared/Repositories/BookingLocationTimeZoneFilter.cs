using System.Linq.Expressions;
using Booking.Shared.Database;
using BookingEntity = Booking.Shared.Database.Entities.Booking;

namespace Booking.Shared.Repositories;

/// <summary>Builds database-translatable predicates for wall-clock bookings at their location.</summary>
public static class BookingLocationTimeZoneFilter
{
    public static (Expression<Func<BookingEntity, bool>> Upcoming, Expression<Func<BookingEntity, bool>> Unresolved) Build(DateTimeOffset now)
    {
        var parameter = Expression.Parameter(typeof(BookingEntity), "booking");
        Expression upcoming = Expression.Constant(false);
        Expression known = Expression.Constant(false);
        foreach (var zone in TimeZoneInfo.GetSystemTimeZones())
        {
            var id = zone.Id;
            var localNow = TimeZoneInfo.ConvertTime(now, zone).DateTime;
            // A wall-clock booking does not record which occurrence of a repeated
            // daylight-saving hour it means. Do not guess during that hour.
            if (zone.IsAmbiguousTime(localNow))
            {
                continue;
            }

            var wallClock = new DateTimeOffset(DateTime.SpecifyKind(localNow, DateTimeKind.Utc));
            Expression<Func<BookingEntity, bool>> sameZone = booking =>
                booking.InvolvedLocations.Any(location => location.Timezone == id) &&
                !booking.InvolvedLocations.Any(location => location.Timezone == null || location.Timezone != id);
            Expression<Func<BookingEntity, bool>> validWallTimes = booking =>
                BookingTimeZoneFunctions.ToLocal(id, BookingTimeZoneFunctions.ToInstant(id, booking.From.DateTime)) == booking.From.DateTime &&
                BookingTimeZoneFunctions.ToLocal(id, BookingTimeZoneFunctions.ToInstant(id, booking.Until.DateTime)) == booking.Until.DateTime;
            sameZone = And(sameZone, validWallTimes);
            var rules = zone.GetAdjustmentRules()
                .Where(rule => rule.DateEnd >= now.UtcDateTime.Date.AddDays(-2))
                .ToList();
            var offsets = rules.SelectMany(rule => new[] { rule.BaseUtcOffsetDelta, rule.BaseUtcOffsetDelta + rule.DaylightDelta })
                .Distinct().ToList();
            var changes = offsets.SelectMany(left => offsets.Select(right => (left - right).Duration()))
                .Where(change => change > TimeSpan.Zero)
                .Distinct();
            sameZone = changes.Select(change => change.TotalMinutes).Select(minutes => (Expression<Func<BookingEntity, bool>>)(booking =>
                BookingTimeZoneFunctions.ToLocal(id, BookingTimeZoneFunctions.ToInstant(id, booking.From.DateTime).AddMinutes(minutes)) !=
                booking.From.DateTime &&
                BookingTimeZoneFunctions.ToLocal(id, BookingTimeZoneFunctions.ToInstant(id, booking.From.DateTime).AddMinutes(-minutes)) !=
                booking.From.DateTime &&
                BookingTimeZoneFunctions.ToLocal(id, BookingTimeZoneFunctions.ToInstant(id, booking.Until.DateTime).AddMinutes(minutes)) !=
                booking.Until.DateTime &&
                BookingTimeZoneFunctions.ToLocal(id, BookingTimeZoneFunctions.ToInstant(id, booking.Until.DateTime).AddMinutes(-minutes)) !=
                booking.Until.DateTime)).Aggregate(sameZone, And);

            Expression<Func<BookingEntity, bool>> notEnded = booking => booking.Until > wallClock;

            var zoneUpcoming = And(sameZone, notEnded);
            upcoming = Expression.OrElse(upcoming, Replace(zoneUpcoming.Body, zoneUpcoming.Parameters[0], parameter));
            known = Expression.OrElse(known, Replace(sameZone.Body, sameZone.Parameters[0], parameter));
        }

        return (Expression.Lambda<Func<BookingEntity, bool>>(upcoming, parameter),
            Expression.Lambda<Func<BookingEntity, bool>>(Expression.Not(known), parameter));
    }

    private static Expression<Func<BookingEntity, bool>> And(
        Expression<Func<BookingEntity, bool>> left,
        Expression<Func<BookingEntity, bool>> right) => Combine(left, right, Expression.AndAlso);

    private static Expression<Func<BookingEntity, bool>> Combine(Expression<Func<BookingEntity, bool>> left,
        Expression<Func<BookingEntity, bool>> right, Func<Expression, Expression, BinaryExpression> operation)
    {
        var rightBody = new ReplaceParameter(right.Parameters[0], left.Parameters[0]).Visit(right.Body);
        return Expression.Lambda<Func<BookingEntity, bool>>(operation(left.Body, rightBody), left.Parameters);
    }

    private static Expression Replace(Expression body, ParameterExpression from, ParameterExpression to) =>
        new ReplaceParameter(from, to).Visit(body);

    private sealed class ReplaceParameter(ParameterExpression from, ParameterExpression to) : ExpressionVisitor
    {
        protected override Expression VisitParameter(ParameterExpression node) => node == from ? to : base.VisitParameter(node);
    }
}
