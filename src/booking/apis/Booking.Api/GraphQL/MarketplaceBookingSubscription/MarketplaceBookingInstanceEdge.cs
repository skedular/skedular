using Booking.Api.GraphQL.RecurringBooking;
using HotChocolate;
using HotChocolate.Types.Pagination;

namespace Booking.Api.GraphQL.MarketplaceBookingSubscription;

[GraphQLDescription("Paginated marketplace booking instance item with its cursor.")]
public sealed class MarketplaceBookingInstanceEdge(RecurringBookingDetails node, string cursor) : Edge<RecurringBookingDetails>(node, cursor);
