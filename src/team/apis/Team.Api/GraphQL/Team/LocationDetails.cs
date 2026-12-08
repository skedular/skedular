using Enterprise.Shared.GraphQL.Types;
using HotChocolate;
using HotChocolate.Types.Composite;

namespace Team.Api.GraphQL.Team;

[GraphQLName("LocationDetails")]
[GraphQLDescription("A location entity referenced by a team's primary location.")]
[EntityKey("id")]
public class LocationDetails(string id) : Node(id);
