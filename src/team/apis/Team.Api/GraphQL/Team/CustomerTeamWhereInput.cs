using HotChocolate;

namespace Team.Api.GraphQL.Team;

[GraphQLName("CustomerTeamWhereInput")]
[GraphQLDescription("Filters for teams visible to a customer.")]
public class CustomerTeamWhereInput
{
    [GraphQLName("organizationId")]
    [GraphQLDescription("Identifier of the organization that owns the team.")]
    public string? OrganizationId { get; set; }

    [GraphQLName("organizationCustomDomain")]
    [GraphQLDescription("Custom domain of the organization used to filter invitations.")]
    public string? OrganizationCustomDomain { get; set; }

    [GraphQLName("customerId")]
    [GraphQLDescription("Identifier of the customer associated with this membership.")]
    public string CustomerId { get; set; } = string.Empty;

    [GraphQLName("nameContains")]
    [GraphQLDescription("Optional text used to match team or member names.")]
    public string? NameContains { get; set; }

    [GraphQLName("primaryLocationIds")]
    [GraphQLDescription("Optional location identifiers used to filter teams.")]
    public IEnumerable<string>? PrimaryLocationIds { get; set; }
}
