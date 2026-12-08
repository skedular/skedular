using HotChocolate;
using HotChocolate.Types.Pagination;

namespace Booking.Api.GraphQL.RecurringBooking;

[GraphQLName("RecurringBookingEdge")]
[GraphQLDescription("Paginated recurring booking item with its cursor.")]
public class RecurringBookingEdge(RecurringBookingDetails node, string cursor) : Edge<RecurringBookingDetails>(node, cursor);
