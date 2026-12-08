using Enterprise.Shared.GraphQL.Types;
using HotChocolate;
using HotChocolate.Types.Composite;

namespace Location.Api.GraphQL.Location;

[GraphQLName("OrganizationDetails")]
[EntityKey("id")]
[Shareable]
[GraphQLDescription("Organization identity and display information for a location.")]
public class OrganizationDetails(string id, string customDomain) : Node(id)
{
    [GraphQLDescription("Custom domain configured for the organization.")]
    [GraphQLName("customDomain")]
    public string? CustomDomain { get; set; } = customDomain;
}
