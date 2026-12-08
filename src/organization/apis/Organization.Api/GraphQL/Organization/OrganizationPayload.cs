using HotChocolate;

namespace Organization.Api.GraphQL.Organization;

[GraphQLName("OrganizationPayload")]
[GraphQLDescription("Result returned by organization mutations, including any operation errors.")]
public class OrganizationPayload
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Organization that owns or scopes the organization payload.")]
    [GraphQLName("organization")]
    public OrganizationDetails Organization { get; set; } = new();
}
