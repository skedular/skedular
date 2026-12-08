using Enterprise.Shared.GraphQL.Types;
using HotChocolate;
using HotChocolate.Types.Composite;

namespace Customer.Api.GraphQL.Customer;

[GraphQLName("LocationDetails")]
[EntityKey("id")]
[GraphQLDescription("A location referenced by its stable identifier.")]
public class LocationDetails(string id) : Node(id);
