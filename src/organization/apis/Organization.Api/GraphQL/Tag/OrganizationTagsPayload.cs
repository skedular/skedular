using HotChocolate;

namespace Organization.Api.GraphQL.Tag;

[GraphQLName("OrganizationTagsPayload")]
[GraphQLDescription("Result returned by organization tags mutations, including any operation errors.")]
public class OrganizationTagsPayload
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Organization tags for the organization tags payload.")]
    [GraphQLName("organizationTags")]
    public IEnumerable<OrganizationTagDetails> OrganizationTags { get; set; } = [];
}
