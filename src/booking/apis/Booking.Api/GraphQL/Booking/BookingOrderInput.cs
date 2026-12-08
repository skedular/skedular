using Booking.Shared.Models;
using Enterprise.Shared.Pagination;
using HotChocolate;

namespace Booking.Api.GraphQL.Booking;

[GraphQLName("BookingOrderInput")]
[GraphQLDescription("Input values for booking order operations.")]
public class BookingOrderInput
{
    [GraphQLDescription("Direction in which to sort the results.")]
    [GraphQLName("direction")]
    public OrderDirection Direction { get; set; }


    [GraphQLDescription("Field by which to sort the results.")]
    [GraphQLName("field")]
    public BookingOrderField Field { get; set; }
}
