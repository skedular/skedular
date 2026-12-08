using Enterprise.Shared.GraphQL.Types;
using HotChocolate;
using HotChocolate.Types.Composite;

namespace Organization.Api.GraphQL.Member;

[GraphQLName("CustomerDetails")]
[EntityKey("id")]
[GraphQLDescription("Detailed information about customer.")]
public class CustomerDetails(string id) : Node(id);
