using Enterprise.Shared.GraphQL.Types;
using HotChocolate;
using HotChocolate.Types;
using HotChocolate.Types.Composite;

namespace Booking.Api.GraphQL.Booking;

[GraphQLName("OrganizationDetails")]
[EntityKey("id")]
[Shareable]
[GraphQLDescription("Detailed information about organization.")]
public class OrganizationDetails(string id, string customDomain) : Node(id)
{
    [GraphQLDescription("Custom domain configured for the organization.")]
    [GraphQLName("customDomain")]
    public string? CustomDomain { get; set; } = customDomain;
}

[ObjectType<OrganizationDetails>]
public static partial class OrganizationDetailsType
{
    [GraphQLDescription("Returns spaces public booking availability by organization custom domain for this Organization.")]
    public static async Task<SpacesPublicBookingAvailabilityDetails> GetSpacesPublicBookingAvailabilityByOrganizationCustomDomainAsync(
        [Parent]
        OrganizationDetails organization,
        [Service]
        PublicBookingAvailabilityDataLoader dataLoader,
        CancellationToken cancellationToken) =>
        await dataLoader.LoadAsync(organization.Id, cancellationToken) ?? new SpacesPublicBookingAvailabilityDetails
        {
            Available = false,
            Message = "Bookings are currently unavailable for this workspace.",
        };
}

[GraphQLName("SpacesPublicBookingAvailabilityDetails")]
[GraphQLDescription("Detailed information about spaces public booking availability.")]
public sealed class SpacesPublicBookingAvailabilityDetails
{
    [GraphQLDescription("Available for the spaces public booking availability.")]
    [GraphQLName("available")]
    public bool Available { get; set; }


    [GraphQLDescription("Human-readable message describing the spaces public booking availability result.")]
    [GraphQLName("message")]
    public string Message { get; set; } = string.Empty;
}
