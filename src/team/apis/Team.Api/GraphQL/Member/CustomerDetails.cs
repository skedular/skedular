using Enterprise.Shared.GraphQL.Types;
using HotChocolate;
using HotChocolate.Types.Composite;

namespace Team.Api.GraphQL.Member;

[GraphQLName("CustomerDetails")]
[GraphQLDescription("A customer entity referenced by a team membership or invitation.")]
[EntityKey("id")]
public class CustomerDetails(string id) : Node(id);
