using Booking.Api.GraphQL.Booking;
using HotChocolate;

namespace Booking.Api.GraphQL.RecurringBooking;

[GraphQLName("RecurringBookingPayload")]
[GraphQLDescription("Result returned by recurring booking mutations, including any operation errors.")]
public class RecurringBookingPayload
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Recurring booking for the recurring booking payload.")]
    [GraphQLName("recurringBooking")]
    public RecurringBookingDetails? RecurringBooking { get; set; }


    [GraphQLDescription("Access denial details for the recurring booking payload.")]
    [GraphQLName("accessError")]
    public SpacesAccessErrorDetails? AccessError { get; set; }
}
