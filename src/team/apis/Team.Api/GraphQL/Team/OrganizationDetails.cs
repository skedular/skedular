using Enterprise.Shared.GraphQL.Types;
using HotChocolate;
using HotChocolate.Types.Composite;

namespace Team.Api.GraphQL.Team;

[GraphQLName("OrganizationDetails")]
[GraphQLDescription("An organization entity that owns a team.")]
[EntityKey("id")]
[Shareable]
public class OrganizationDetails(string id, string customDomain) : Node(id)
{
    [GraphQLName("customDomain")]
    [GraphQLDescription("Custom domain used to identify the organization in public-facing URLs.")]
    public string? CustomDomain { get; set; } = customDomain;
}
