using Booking.Api.GraphQL.Booking;
using Enterprise.Shared.GraphQL.Types;
using HotChocolate;
using HotChocolate.Types;

namespace Booking.Api.GraphQL.RecurringBooking;

[GraphQLName("RecurringBookingDetails")]
[GraphQLDescription("Detailed information about recurring booking.")]
public class RecurringBookingDetails : Node
{
    [GraphQLDescription("Time boundary for from.")]
    [GraphQLName("from")]
    public DateTimeOffset From { get; set; }


    [GraphQLDescription("Time boundary for until.")]
    [GraphQLName("until")]
    public DateTimeOffset Until { get; set; }


    [GraphQLDescription("Category assigned to the recurring booking.")]
    [GraphQLName("category")]
    public BookingCategoryDetails Category { get; set; } = new();


    [GraphQLDescription("Channel through which the recurring booking was created.")]
    [GraphQLName("channel")]
    public BookingChannelDetails Channel { get; set; } = new();


    [GraphQLDescription("Frequency for the recurring booking.")]
    [GraphQLName("frequency")]
    public BookingFrequencyDetails Frequency { get; set; } = new();


    [GraphQLDescription("Interval for the recurring booking.")]
    [GraphQLName("interval")]
    public int Interval { get; set; }


    [GraphQLDescription("By month day for the recurring booking.")]
    [GraphQLName("byMonthDay")]
    public int? ByMonthDay { get; set; }


    [GraphQLDescription("By set position for the recurring booking.")]
    [GraphQLName("bySetPosition")]
    public int? BySetPosition { get; set; }


    [GraphQLDescription("By week days for the recurring booking.")]
    [GraphQLName("byWeekDays")]
    public IEnumerable<DayOfWeekDetails> ByWeekDays { get; set; } = [];


    [GraphQLDescription("End type for the recurring booking.")]
    [GraphQLName("endType")]
    public BookingRecurrenceEndTypeDetails EndType { get; set; } = new();


    [GraphQLDescription("Time boundary for start date.")]
    [GraphQLName("startDate")]
    public DateTimeOffset StartDate { get; set; }


    [GraphQLDescription("Time boundary for end date.")]
    [GraphQLName("endDate")]
    public DateTimeOffset? EndDate { get; set; }


    [GraphQLDescription("Occurrence count for the recurring booking.")]
    [GraphQLName("occurrenceCount")]
    public int? OccurrenceCount { get; set; }


    [GraphQLDescription("Skipped dates for the recurring booking.")]
    [GraphQLName("skippedDates")]
    public IEnumerable<DateTimeOffset> SkippedDates { get; set; } = [];


    [GraphQLDescription("Requested resources for the recurring booking.")]
    [GraphQLName("requestedResources")]
    public IEnumerable<ResourceDetails> RequestedResources { get; set; } = [];

    [GraphQLName("involvedCustomerIds")]
    public IEnumerable<string> InvolvedCustomerIds { get; set; } = [];

    [GraphQLName("involvedOrganizationIds")]
    public IEnumerable<(string Id, string CustomDomain)> InvolvedOrganizationIds { get; set; } = [];

    [GraphQLName("involvedTeamIds")]
    public IEnumerable<string> InvolvedTeamIds { get; set; } = [];

    [GraphQLName("createdByCustomerId")]
    public string? CreatedByCustomerId { get; set; }

    [GraphQLName("lastModifiedByCustomerId")]
    public string? LastModifiedByCustomerId { get; set; }

    [GraphQLName("deletedByCustomerId")]
    public string? DeletedByCustomerId { get; set; }


    [GraphQLDescription("Marketplace booking linked to the recurring booking.")]
    [GraphQLName("marketplaceBooking")]
    public MarketplaceBookingDetails? MarketplaceBooking { get; set; }


    [GraphQLDescription("Identifiers for the related marketplace booking subscription record.")]
    [GraphQLName("marketplaceBookingSubscriptionId")]
    public string? MarketplaceBookingSubscriptionId { get; set; }
}

[ObjectType<RecurringBookingDetails>]
public static partial class RecurringBookingDetailsType
{
    static partial void Configure(IObjectTypeDescriptor<RecurringBookingDetails> descriptor)
    {
        descriptor.Ignore(item => item.InvolvedCustomerIds);
        descriptor.Ignore(item => item.CreatedByCustomerId);
        descriptor.Ignore(item => item.LastModifiedByCustomerId);
        descriptor.Ignore(item => item.DeletedByCustomerId);
        descriptor.Ignore(item => item.InvolvedOrganizationIds);
        descriptor.Ignore(item => item.InvolvedTeamIds);
    }

    [GraphQLDescription("Returns involved customers for this RecurringBooking.")]
    public static IEnumerable<CustomerDetails> GetInvolvedCustomers([Parent] RecurringBookingDetails item) =>
        item.InvolvedCustomerIds.Select(id => new CustomerDetails(id));

    [GraphQLDescription("Returns created by customer for this RecurringBooking.")]
    public static CustomerDetails? GetCreatedByCustomer([Parent] RecurringBookingDetails item) =>
        string.IsNullOrWhiteSpace(item.CreatedByCustomerId) ? null : new CustomerDetails(item.CreatedByCustomerId);

    [GraphQLDescription("Returns last modified by customer for this RecurringBooking.")]
    public static CustomerDetails? GetLastModifiedByCustomer([Parent] RecurringBookingDetails item) =>
        string.IsNullOrWhiteSpace(item.LastModifiedByCustomerId) ? null : new CustomerDetails(item.LastModifiedByCustomerId);

    [GraphQLDescription("Returns deleted by customer for this RecurringBooking.")]
    public static CustomerDetails? GetDeletedByCustomer([Parent] RecurringBookingDetails item) =>
        string.IsNullOrWhiteSpace(item.DeletedByCustomerId) ? null : new CustomerDetails(item.DeletedByCustomerId);

    [GraphQLDescription("Returns involved organizations for this RecurringBooking.")]
    public static IEnumerable<OrganizationDetails> GetInvolvedOrganizations([Parent] RecurringBookingDetails item) =>
        item.InvolvedOrganizationIds.Select(tuple => new OrganizationDetails(tuple.Id, tuple.CustomDomain));

    [GraphQLDescription("Returns involved teams for this RecurringBooking.")]
    public static IEnumerable<TeamDetails> GetInvolvedTeams([Parent] RecurringBookingDetails item) =>
        item.InvolvedTeamIds.Select(id => new TeamDetails(id));

    [GraphQLDescription("Returns failure for this RecurringBooking.")]
    public static Task<MarketplaceBookingFailureDetails?> GetFailure(
        [Parent]
        RecurringBookingDetails item,
        [Service]
        RecurringBookingFailureDataLoader dataLoader,
        CancellationToken cancellationToken) =>
        dataLoader.LoadAsync(item.Id, cancellationToken);
}
