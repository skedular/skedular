using Enterprise.Shared.GraphQL.Types;
using HotChocolate;
using HotChocolate.Types.Composite;

namespace Customer.Api.GraphQL.Customer;

[GraphQLName("OrganizationDetails")]
[EntityKey("id")]
[Shareable]
[GraphQLDescription("An organization referenced by its stable identifier and custom domain.")]
public class OrganizationDetails(string id, string customDomain) : Node(id)
{
    [GraphQLName("customDomain")]
    [GraphQLDescription("The organization's custom domain, when configured.")]
    public string? CustomDomain { get; set; } = customDomain;
}
