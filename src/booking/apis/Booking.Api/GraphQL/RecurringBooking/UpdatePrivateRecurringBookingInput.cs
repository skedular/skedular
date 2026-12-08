using Api.Shared.Services.Models;
using Booking.Api.Models;
using Booking.Shared.Models;
using HotChocolate;

namespace Booking.Api.GraphQL.RecurringBooking;

[GraphQLName("UpdatePrivateRecurringBookingInput")]
[GraphQLDescription("Input values for update private recurring booking operations.")]
public class UpdatePrivateRecurringBookingInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Stable identifier for this operation.")]
    [GraphQLName("id")]
    public string Id { get; set; } = string.Empty;


    [GraphQLDescription("Fields to update; omitted fields retain their current values.")]
    [GraphQLName("fieldsToUpdate")]
    public HashSet<PrivateRecurringBookingPatchField> FieldsToUpdate { get; set; } = [];


    [GraphQLDescription("Identifiers for the related customer record.")]
    [GraphQLName("customerIds")]
    public IEnumerable<string> CustomerIds { get; set; } = [];


    [GraphQLDescription("Identifiers for the related organization record.")]
    [GraphQLName("organizationIds")]
    public IEnumerable<string>? OrganizationIds { get; set; }


    [GraphQLDescription("Organization custom domains used to scope the request.")]
    [GraphQLName("organizationCustomDomains")]
    public IEnumerable<string>? OrganizationCustomDomains { get; set; }


    [GraphQLDescription("Identifiers for the related team record.")]
    [GraphQLName("teamIds")]
    public IEnumerable<string>? TeamIds { get; set; } = [];


    [GraphQLDescription("Identifiers for the related requested resource record.")]
    [GraphQLName("requestedResourceIds")]
    public IEnumerable<string>? RequestedResourceIds { get; set; } = [];


    [GraphQLDescription("Time boundary for from.")]
    [GraphQLName("from")]
    public DateTimeOffset From { get; set; }


    [GraphQLDescription("Time boundary for until.")]
    [GraphQLName("until")]
    public DateTimeOffset Until { get; set; }


    [GraphQLDescription("Frequency value to set on the update private recurring booking request.")]
    [GraphQLName("frequency")]
    public BookingFrequency Frequency { get; set; }


    [GraphQLDescription("Interval value to set on the update private recurring booking request.")]
    [GraphQLName("interval")]
    public int Interval { get; set; }


    [GraphQLDescription("By month day value to set on the update private recurring booking request.")]
    [GraphQLName("byMonthDay")]
    public int? ByMonthDay { get; set; }


    [GraphQLDescription("By set position value to set on the update private recurring booking request.")]
    [GraphQLName("bySetPosition")]
    public int? BySetPosition { get; set; }


    [GraphQLDescription("By week days value to set on the update private recurring booking request.")]
    [GraphQLName("byWeekDays")]
    public IEnumerable<DayOfWeek> ByWeekDays { get; set; } = [];


    [GraphQLDescription("End type value to set on the update private recurring booking request.")]
    [GraphQLName("endType")]
    public RecurringBookingEndType EndType { get; set; }


    [GraphQLDescription("Time boundary for start date.")]
    [GraphQLName("startDate")]
    public DateTimeOffset StartDate { get; set; }


    [GraphQLDescription("Time boundary for end date.")]
    [GraphQLName("endDate")]
    public DateTimeOffset? EndDate { get; set; }


    [GraphQLDescription("Occurrence count value to set on the update private recurring booking request.")]
    [GraphQLName("occurrenceCount")]
    public int? OccurrenceCount { get; set; }


    [GraphQLDescription("Skipped dates value to set on the update private recurring booking request.")]
    [GraphQLName("skippedDates")]
    public IEnumerable<DateTimeOffset>? SkippedDates { get; set; } = [];


    [GraphQLDescription("Booking category for the requested booking.")]
    [GraphQLName("category")]
    public BookingCategory? Category { get; set; }
}
