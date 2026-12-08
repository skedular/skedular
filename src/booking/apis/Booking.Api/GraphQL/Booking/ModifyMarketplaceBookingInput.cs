using Booking.Shared.Models;
using HotChocolate;

namespace Booking.Api.GraphQL.Booking;

[GraphQLName("ModifyMarketplaceBookingInput")]
[GraphQLDescription("Input values for modify marketplace booking operations.")]
public sealed class ModifyMarketplaceBookingInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Identifiers for the related booking record.")]
    [GraphQLName("bookingId")]
    public required string BookingId { get; set; }


    [GraphQLDescription("Identifiers for the related entitlement record.")]
    [GraphQLName("entitlementId")]
    public string? EntitlementId { get; set; }


    [GraphQLDescription("Expected version value to set on the modify marketplace booking request.")]
    [GraphQLName("expectedVersion")]
    public required int ExpectedVersion { get; set; }


    [GraphQLDescription("Time boundary for from.")]
    [GraphQLName("from")]
    public required DateTimeOffset From { get; set; }


    [GraphQLDescription("Time boundary for until.")]
    [GraphQLName("until")]
    public required DateTimeOffset Until { get; set; }


    [GraphQLDescription("Identifiers for the related resource record.")]
    [GraphQLName("resourceIds")]
    public IReadOnlyCollection<string>? ResourceIds { get; set; }


    [GraphQLDescription("Explanation for the requested change or decision.")]
    [GraphQLName("reason")]
    public required string Reason { get; set; }


    [GraphQLDescription("Actor kind value to set on the modify marketplace booking request.")]
    [GraphQLName("actorKind")]
    public MarketplaceBookingModificationActorKind ActorKind { get; set; } = MarketplaceBookingModificationActorKind.Customer;
}
