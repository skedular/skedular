using HotChocolate;

namespace Booking.Shared.Models;

[GraphQLDescription("Values that describe booking in the Booking API.")]
public enum BookingFrequency
{
    [GraphQLDescription("Repeats the booking daily.")]
    Daily,

    [GraphQLDescription("Repeats the booking weekly.")]
    Weekly,

    [GraphQLDescription("Monthly.")]
    Monthly,
}

public static class BookingFrequencyConstants
{
    public const string Daily = "DAILY";
    public const string Weekly = "WEEKLY";
    public const string Monthly = "MONTHLY";
}

public static class BookingFrequencyExtensions
{
    extension(string src)
    {
        public BookingFrequency ToBookingFrequency() =>
            src switch
            {
                BookingFrequencyConstants.Daily => BookingFrequency.Daily,
                BookingFrequencyConstants.Weekly => BookingFrequency.Weekly,
                BookingFrequencyConstants.Monthly => BookingFrequency.Monthly,
                _ => throw new ArgumentOutOfRangeException(null,
                    "Unexpected value encountered. Update enum mapping or caller input to include this case."),
            };
    }

    extension(BookingFrequency src)
    {
        public string ToBookingFrequency() =>
            src switch
            {
                BookingFrequency.Daily => BookingFrequencyConstants.Daily,
                BookingFrequency.Weekly => BookingFrequencyConstants.Weekly,
                BookingFrequency.Monthly => BookingFrequencyConstants.Monthly,
                _ => throw new ArgumentOutOfRangeException(null,
                    "Unexpected value encountered. Update enum mapping or caller input to include this case."),
            };

        public string ToBookingFrequencyName() =>
            src switch
            {
                BookingFrequency.Daily => "Daily",
                BookingFrequency.Weekly => "Weekly",
                BookingFrequency.Monthly => "Monthly",
                _ => throw new ArgumentOutOfRangeException(null,
                    "Unexpected value encountered. Update enum mapping or caller input to include this case."),
            };
    }
}
