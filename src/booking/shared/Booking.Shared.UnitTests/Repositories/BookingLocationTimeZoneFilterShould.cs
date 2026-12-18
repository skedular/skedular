using Booking.Shared.Database;
using Booking.Shared.Database.Entities;
using Booking.Shared.Repositories;
using Enterprise.Shared.Database;
using Enterprise.Shared.Pagination;
using Microsoft.EntityFrameworkCore;
using BookingEntity = Booking.Shared.Database.Entities.Booking;

namespace Booking.Shared.UnitTests.Repositories;

public class BookingLocationTimeZoneFilterShould
{
    [Fact]
    public void FilterByLocationWallClockInsteadOfViewerOrUtcTime()
    {
        var now = DateTimeOffset.Parse("2026-12-04T21:15:00Z"); // 10:15 on December 5 in Auckland
        var filters = BookingLocationTimeZoneFilter.Build(now);
        var upcoming = filters.Upcoming.Compile();
        var aucklandPast = new BookingEntity
        {
            From = DateTimeOffset.Parse("2026-12-05T09:00:00Z"),
            Until = DateTimeOffset.Parse("2026-12-05T10:00:00Z"),
            InvolvedLocations =
            [
                new Location
                {
                    Timezone = "Pacific/Auckland",
                },
            ],
        };
        var newYorkFuture = new BookingEntity
        {
            From = DateTimeOffset.Parse("2026-12-05T09:00:00Z"),
            Until = DateTimeOffset.Parse("2026-12-05T10:00:00Z"),
            InvolvedLocations =
            [
                new Location
                {
                    Timezone = "America/New_York",
                },
            ],
        };

        upcoming(aucklandPast).ShouldBeFalse();
        upcoming(newYorkFuture).ShouldBeTrue();
    }

    [Fact]
    public void TreatRepeatedAutumnHourAsUnresolved()
    {
        var filters = BookingLocationTimeZoneFilter.Build(DateTimeOffset.Parse("2026-11-01T05:30:00Z"));
        var booking = new BookingEntity
        {
            Until = DateTimeOffset.Parse("2026-11-01T01:15:00Z"),
            InvolvedLocations =
            [
                new Location
                {
                    Timezone = "America/New_York",
                },
            ],
        };
        filters.Unresolved.Compile()(booking).ShouldBeTrue();
    }

    [Fact]
    public void PreserveBookingsWithMissingInvalidOrConflictingTimeZonesAsUnresolved()
    {
        var filters = BookingLocationTimeZoneFilter.Build(DateTimeOffset.Parse("2026-12-04T21:15:00Z"));
        var unresolved = filters.Unresolved.Compile();
        unresolved(new BookingEntity
        {
            InvolvedLocations = [],
        }).ShouldBeTrue();
        unresolved(new BookingEntity
        {
            InvolvedLocations =
            [
                new Location
                {
                    Timezone = null,
                },
            ],
        }).ShouldBeTrue();
        unresolved(new BookingEntity
        {
            InvolvedLocations =
            [
                new Location
                {
                    Timezone = "invalid-zone",
                },
            ],
        }).ShouldBeTrue();
        unresolved(new BookingEntity
        {
            InvolvedLocations =
            [
                new Location
                {
                    Timezone = "Pacific/Auckland",
                },
                new Location
                {
                    Timezone = "America/New_York",
                },
            ],
        }).ShouldBeTrue();
        unresolved(new BookingEntity
        {
            From = DateTimeOffset.Parse("2026-12-05T09:00:00Z"),
            Until = DateTimeOffset.Parse("2026-12-05T10:00:00Z"),
            InvolvedLocations =
            [
                new Location
                {
                    Timezone = "Pacific/Auckland",
                },
            ],
        }).ShouldBeFalse();
    }

    [Fact]
    public void KeepFutureRepeatedDaylightSavingTimesOutOfUpcomingBookings()
    {
        var now = DateTimeOffset.Parse("2026-10-01T12:00:00Z");
        var filters = BookingLocationTimeZoneFilter.Build(now);
        var booking = new BookingEntity
        {
            From = DateTimeOffset.Parse("2026-11-01T01:15:00Z"),
            Until = DateTimeOffset.Parse("2026-11-01T01:45:00Z"),
            InvolvedLocations =
            [
                new Location
                {
                    Timezone = "America/New_York",
                },
            ],
        };
        filters.Unresolved.Compile()(booking).ShouldBeTrue();
        filters.Upcoming.Compile()(booking).ShouldBeFalse();
    }

    [Fact]
    public void DetectHalfHourDaylightSavingOverlap()
    {
        var now = DateTimeOffset.Parse("2026-03-01T00:00:00Z");
        var filters = BookingLocationTimeZoneFilter.Build(now);
        var booking = new BookingEntity
        {
            From = DateTimeOffset.Parse("2026-04-05T01:45:00Z"),
            Until = DateTimeOffset.Parse("2026-04-05T02:30:00Z"),
            InvolvedLocations =
            [
                new Location
                {
                    Timezone = "Australia/Lord_Howe",
                },
            ],
        };
        filters.Unresolved.Compile()(booking).ShouldBeTrue();
        filters.Upcoming.Compile()(booking).ShouldBeFalse();
    }

    [Fact]
    public void KeepSkippedDaylightSavingTimesOutOfUpcomingBookings()
    {
        var filters = BookingLocationTimeZoneFilter.Build(DateTimeOffset.Parse("2026-03-07T12:00:00Z"));
        var booking = new BookingEntity
        {
            From = DateTimeOffset.Parse("2026-03-08T02:15:00Z"),
            Until = DateTimeOffset.Parse("2026-03-08T03:15:00Z"),
            InvolvedLocations =
            [
                new Location
                {
                    Timezone = "America/New_York",
                },
            ],
        };
        filters.Unresolved.Compile()(booking).ShouldBeTrue();
        filters.Upcoming.Compile()(booking).ShouldBeFalse();
    }

    [Fact]
    public void OrderUsingActualInstantsAcrossLocations()
    {
        var auckland = BookingTimeZoneFunctions.ToInstant("Pacific/Auckland", new DateTime(2026, 12, 6, 9, 0, 0));
        var newYork = BookingTimeZoneFunctions.ToInstant("America/New_York", new DateTime(2026, 12, 5, 16, 0, 0));
        auckland.ShouldBeLessThan(newYork);
    }

    [Fact]
    public void TranslateLocationPredicatesToPostgresBeforePagination()
    {
        var options = new DbContextOptionsBuilder<BookingDbContext>().UseNpgsql("Host=localhost;Database=unused;Username=unused;Password=unused")
            .Options;
        using var context = new BookingDbContext(options, new CustomDbContextOptions<BookingDbContext>
        {
            IsPooled = false,
            IsPostgisEnabled = true,
        });
        var filters = BookingLocationTimeZoneFilter.Build(DateTimeOffset.Parse("2026-12-04T21:15:00Z"));
        var upcomingSql = context.Booking.Where(filters.Upcoming)
            .ApplyOrdering(BookingRepository.GetLocationInstantPaginationFields())
            .Take(3).ToQueryString();
        var unresolvedSql = context.Booking.Where(filters.Unresolved).ToQueryString();
        upcomingSql.ShouldContain("DISTINCT");
        upcomingSql.ShouldContain("LIMIT");
        upcomingSql.ShouldContain("timezone");
        unresolvedSql.ShouldContain("NOT");
        upcomingSql.ShouldContain("booking_location_time_zone_matches");
        unresolvedSql.ShouldContain("booking_location_time_zone_matches");
        upcomingSql.Length.ShouldBeLessThan(20000);
        unresolvedSql.Length.ShouldBeLessThan(20000);
    }
}
