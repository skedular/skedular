using Booking.Shared.Models;
using Enterprise.Shared.Pagination;
using HotChocolate;

namespace Booking.Api.GraphQL.RecurringBooking;

[GraphQLName("RecurringBookingOrderInput")]
[GraphQLDescription("Input values for recurring booking order operations.")]
public class RecurringBookingOrderInput
{
    [GraphQLDescription("Direction in which to sort the results.")]
    [GraphQLName("direction")]
    public OrderDirection Direction { get; set; }


    [GraphQLDescription("Field by which to sort the results.")]
    [GraphQLName("field")]
    public RecurringBookingOrderField Field { get; set; }
}
