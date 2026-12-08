using Enterprise.Shared.GraphQL.Types;
using HotChocolate;

namespace Organization.Api.GraphQL.Organization;

[GraphQLName("OrganizationTermsOfUse")]
[GraphQLDescription("Detailed information about organization terms of use.")]
public class OrganizationTermsOfUse : Node
{
    [GraphQLDescription("Terms for the organization terms of use.")]
    [GraphQLName("terms")]
    public string Terms { get; set; } = string.Empty;
}
