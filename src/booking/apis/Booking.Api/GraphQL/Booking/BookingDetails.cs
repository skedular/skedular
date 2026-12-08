using Api.Shared.Services;
using Booking.Api.GraphQL.RecurringBooking;
using Booking.Api.Mappers;
using Booking.Api.Services;
using Enterprise.Shared.GraphQL.Types;
using HotChocolate;
using HotChocolate.Types;

namespace Booking.Api.GraphQL.Booking;

[GraphQLName("BookingDetails")]
[GraphQLDescription("Detailed information about booking.")]
public class BookingDetails : Node
{
    [GraphQLDescription("Entity framework version for the booking.")]
    [GraphQLName("entityFrameworkVersion")]
    public uint EntityFrameworkVersion { get; set; }


    [GraphQLDescription("Time boundary for from.")]
    [GraphQLName("from")]
    public DateTimeOffset From { get; set; }


    [GraphQLDescription("Time boundary for until.")]
    [GraphQLName("until")]
    public DateTimeOffset Until { get; set; }


    [GraphQLDescription("Notes for the booking.")]
    [GraphQLName("notes")]
    public string? Notes { get; set; }


    [GraphQLDescription("Category assigned to the booking.")]
    [GraphQLName("category")]
    public BookingCategoryDetails Category { get; set; } = new();


    [GraphQLDescription("Channel through which the booking was created.")]
    [GraphQLName("channel")]
    public BookingChannelDetails Channel { get; set; } = new();


    [GraphQLDescription("Booking resources for the booking.")]
    [GraphQLName("bookingResources")]
    public IEnumerable<BookingResourceDetails> BookingResources { get; set; } = [];

    [GraphQLName("involvedCustomerIds")]
    public IEnumerable<string> InvolvedCustomerIds { get; set; } = [];

    [GraphQLName("involvedOrganizationIds")]
    public IEnumerable<(string Id, string CustomDomain)> InvolvedOrganizationIds { get; set; } = [];


    [GraphQLDescription("Involved locations for the booking.")]
    [GraphQLName("involvedLocations")]
    public IEnumerable<LocationDetails> InvolvedLocations { get; set; } = [];

    [GraphQLName("involvedTeamIds")]
    public IEnumerable<string> InvolvedTeamIds { get; set; } = [];

    [GraphQLName("createdByCustomerId")]
    public string? CreatedByCustomerId { get; set; }

    [GraphQLName("lastModifiedByCustomerId")]
    public string? LastModifiedByCustomerId { get; set; }

    [GraphQLName("deletedByCustomerId")]
    public string? DeletedByCustomerId { get; set; }


    [GraphQLDescription("Recurring booking for the booking.")]
    [GraphQLName("recurringBooking")]
    public RecurringBookingDetails? RecurringBooking { get; set; }


    [GraphQLDescription("Marketplace booking linked to the booking.")]
    [GraphQLName("marketplaceBooking")]
    public MarketplaceBookingDetails? MarketplaceBooking { get; set; }


    [GraphQLDescription("Cancellation policy overridden for the booking.")]
    [GraphQLName("cancellationPolicyOverridden")]
    public bool CancellationPolicyOverridden { get; set; }


    [GraphQLDescription("Cancellation override reason for the booking.")]
    [GraphQLName("cancellationOverrideReason")]
    public string? CancellationOverrideReason { get; set; }


    [GraphQLDescription("Has recurring instance overrides for the booking.")]
    [GraphQLName("hasRecurringInstanceOverrides")]
    public bool? HasRecurringInstanceOverrides { get; set; }

    [GraphQLDescription("Returns arrears invoices for this Booking.")]
    [UseResolverScope]
    public async Task<IEnumerable<OrganizationArrearsInvoiceDetails>> GetArrearsInvoicesAsync(
        [Service]
        BookingArrearsInvoicesDataLoader dataLoader,
        [Parent]
        BookingDetails booking,
        CancellationToken cancellationToken) =>
        await dataLoader.LoadAsync(booking.Id, cancellationToken) ?? [];

    [GraphQLDescription("Returns marketplace booking modifications for this Booking.")]
    [UseResolverScope]
    public async Task<IReadOnlyList<MarketplaceBookingModificationDetails>> GetMarketplaceBookingModificationsAsync(
        [Service]
        BookingModificationHistoryDataLoader dataLoader,
        [Parent]
        BookingDetails booking,
        CancellationToken cancellationToken) =>
        await dataLoader.LoadAsync(booking.Id, cancellationToken) ?? [];

    [GraphQLDescription("Returns marketplace booking resource selection for this Booking.")]
    [UseResolverScope]
    public async Task<MarketplaceBookingResourceSelectionDetails> GetMarketplaceBookingResourceSelectionAsync(
        [GraphQLDescription("Start of the period for which resource selection is requested.")]
        DateTimeOffset? from,
        [GraphQLDescription("End of the period for which resource selection is requested.")]
        DateTimeOffset? until,
        [GraphQLDescription("Optional location identifier used to filter eligible resources.")]
        string? locationId,
        [Service]
        IMarketplaceBookingModificationService marketplaceBookingModificationService,
        [Service]
        IGraphQlMapper graphQlMapper,
        [Parent]
        BookingDetails booking,
        CancellationToken cancellationToken)
    {
        MarketplaceBookingResourceSelection selection;
        try
        {
            selection = await marketplaceBookingModificationService.GetResourceSelectionAsync(booking.Id, from, until, locationId,
                cancellationToken);
        }
        catch (UnauthorizedAccessException)
        {
            return new MarketplaceBookingResourceSelectionDetails();
        }
        catch (CustomerNotFound)
        {
            return new MarketplaceBookingResourceSelectionDetails();
        }

        return new MarketplaceBookingResourceSelectionDetails
        {
            CanSelectResources = selection.CanSelectResources,
            MaximumResourceCount = selection.MaximumResourceCount,
            EligibleResources = [.. graphQlMapper.MapTo(selection.EligibleResources)],
            AvailableResourceIds = [.. selection.AvailableResourceIds],
            EligibleLocations =
            [
                .. selection.EligibleLocations.Select(location => new LocationDetails
                {
                    Id = location.Id,
                    Name = location.Name ?? string.Empty,
                }),
            ],
        };
    }
}

[ObjectType<BookingDetails>]
public static partial class BookingDetailsType
{
    static partial void Configure(IObjectTypeDescriptor<BookingDetails> descriptor)
    {
        descriptor.Ignore(item => item.InvolvedCustomerIds);
        descriptor.Ignore(item => item.CreatedByCustomerId);
        descriptor.Ignore(item => item.LastModifiedByCustomerId);
        descriptor.Ignore(item => item.DeletedByCustomerId);
        descriptor.Ignore(item => item.InvolvedOrganizationIds);
        descriptor.Ignore(item => item.InvolvedTeamIds);
    }

    [GraphQLDescription("Returns involved customers for this Booking.")]
    public static IEnumerable<CustomerDetails> GetInvolvedCustomers([Parent] BookingDetails item) =>
        item.InvolvedCustomerIds.Select(id => new CustomerDetails(id));

    [GraphQLDescription("Returns created by customer for this Booking.")]
    public static CustomerDetails? GetCreatedByCustomer([Parent] BookingDetails item) =>
        string.IsNullOrWhiteSpace(item.CreatedByCustomerId) ? null : new CustomerDetails(item.CreatedByCustomerId);

    [GraphQLDescription("Returns last modified by customer for this Booking.")]
    public static CustomerDetails? GetLastModifiedByCustomer([Parent] BookingDetails item) =>
        string.IsNullOrWhiteSpace(item.LastModifiedByCustomerId) ? null : new CustomerDetails(item.LastModifiedByCustomerId);

    [GraphQLDescription("Returns deleted by customer for this Booking.")]
    public static CustomerDetails? GetDeletedByCustomer([Parent] BookingDetails item) =>
        string.IsNullOrWhiteSpace(item.DeletedByCustomerId) ? null : new CustomerDetails(item.DeletedByCustomerId);

    [GraphQLDescription("Returns involved organizations for this Booking.")]
    public static IEnumerable<OrganizationDetails> GetInvolvedOrganizations([Parent] BookingDetails item) =>
        item.InvolvedOrganizationIds.Select(tuple => new OrganizationDetails(tuple.Id, tuple.CustomDomain));

    [GraphQLDescription("Returns involved teams for this Booking.")]
    public static IEnumerable<TeamDetails> GetInvolvedTeams([Parent] BookingDetails item) =>
        item.InvolvedTeamIds.Select(id => new TeamDetails(id));

    [GraphQLDescription("Returns failure for this Booking.")]
    public static Task<MarketplaceBookingFailureDetails?> GetFailureAsync(
        [Service]
        BookingFailureDataLoader dataLoader,
        [Parent]
        BookingDetails item,
        CancellationToken cancellationToken) =>
        dataLoader.LoadAsync(item.Id, cancellationToken);


    [GraphQLDescription("Returns cancellation availability for this Booking.")]
    public static async Task<MarketplaceCancellationAvailabilityDetails> GetCancellationAvailabilityAsync(
        [Parent]
        BookingDetails item,
        [Service]
        BookingCancellationAvailabilityDataLoader dataLoader,
        CancellationToken cancellationToken)
    {
        var availability = await dataLoader.LoadAsync(item.Id, cancellationToken) ??
                           new MarketplaceCancellationAvailability(false, false, false, "This booking is not available for cancellation.");
        return new MarketplaceCancellationAvailabilityDetails
        {
            CanCancel = availability.CanCancel,
            RequiresReason = availability.RequiresReason,
            IsPolicyOverride = availability.IsPolicyOverride,
            UnavailableReason = availability.UnavailableReason,
            IsCreditFunded = availability.IsCreditFunded,
            CreditOutcome = availability.CreditOutcome,
        };
    }
}
