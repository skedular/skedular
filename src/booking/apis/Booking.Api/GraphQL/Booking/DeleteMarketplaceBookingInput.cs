using HotChocolate;

namespace Booking.Api.GraphQL.Booking;

[GraphQLName("DeleteMarketplaceBookingInput")]
[GraphQLDescription("Input values for delete marketplace booking operations.")]
public class DeleteMarketplaceBookingInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Stable identifier for this operation.")]
    [GraphQLName("id")]
    public required string Id { get; set; }


    [GraphQLDescription("Cancellation override reason value to set on the delete marketplace booking request.")]
    [GraphQLName("cancellationOverrideReason")]
    public string? CancellationOverrideReason { get; set; }
}
