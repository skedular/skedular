using Enterprise.Shared.GraphQL.Types;
using HotChocolate;
using HotChocolate.Types.Composite;

namespace Booking.Api.GraphQL.Booking;

[GraphQLName("TeamDetails")]
[EntityKey("id")]
[GraphQLDescription("Detailed information about team.")]
public class TeamDetails(string id) : Node(id);
