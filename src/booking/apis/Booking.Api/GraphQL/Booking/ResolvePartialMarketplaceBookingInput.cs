using HotChocolate;

namespace Booking.Api.GraphQL.Booking;

[GraphQLDescription("Input values for resolve partial marketplace booking operations.")]
public sealed class ResolvePartialMarketplaceBookingInput
{
    [GraphQLDescription("Stable identifier for this operation.")]
    public string Id { get; set; } = string.Empty;

    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    public string? ClientMutationId { get; set; }
}
