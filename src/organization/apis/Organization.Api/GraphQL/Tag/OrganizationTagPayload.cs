using HotChocolate;

namespace Organization.Api.GraphQL.Tag;

[GraphQLName("OrganizationTagPayload")]
[GraphQLDescription("Result returned by organization tag mutations, including any operation errors.")]
public class OrganizationTagPayload
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Organization tag for the organization tag payload.")]
    [GraphQLName("organizationTag")]
    public OrganizationTagDetails OrganizationTag { get; set; } = new();
}
