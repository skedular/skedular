using Booking.Shared.Models;
using HotChocolate;

namespace Booking.Api.Models;

[GraphQLName("PrivateBookingPatchField")]
[GraphQLDescription("Values that describe private booking in the Booking API.")]
public enum PrivateBookingPatchField
{
    [GraphQLDescription("Update the participants field.")]
    Participants,

    [GraphQLDescription("Update the schedule field.")]
    Schedule,

    [GraphQLDescription("Notes.")]
    Notes,

    [GraphQLDescription("Update the category field.")]
    Category,

    [GraphQLDescription("Resources.")]
    Resources,
}

[GraphQLName("MarketplaceBookingPatchField")]
[GraphQLDescription("Values that describe marketplace booking in the Booking API.")]
public enum MarketplaceBookingPatchField
{
    [GraphQLDescription("Update the participants field.")]
    Participants,

    [GraphQLDescription("Update the notes field.")]
    Notes,

    [GraphQLDescription("Category.")]
    Category,
}

[GraphQLName("PrivateRecurringBookingPatchField")]
[GraphQLDescription("Values that describe private recurring booking in the Booking API.")]
public enum PrivateRecurringBookingPatchField
{
    [GraphQLDescription("Update the participants field.")]
    Participants,

    [GraphQLDescription("Update the requested resources field.")]
    RequestedResources,

    [GraphQLDescription("Schedule.")]
    Schedule,

    [GraphQLDescription("Recurrence.")]
    Recurrence,

    [GraphQLDescription("Update the skipped dates field.")]
    SkippedDates,

    [GraphQLDescription("Update the category field.")]
    Category,
}

public record PrivateBookingPatchRequest(
    Shared.Models.Booking Booking,
    IReadOnlySet<PrivateBookingPatchField> FieldsToUpdate);

public record MarketplaceBookingPatchRequest(
    Shared.Models.Booking Booking,
    IReadOnlySet<MarketplaceBookingPatchField> FieldsToUpdate);

public record PrivateRecurringBookingPatchRequest(
    RecurringBooking RecurringBooking,
    IReadOnlySet<PrivateRecurringBookingPatchField> FieldsToUpdate);
