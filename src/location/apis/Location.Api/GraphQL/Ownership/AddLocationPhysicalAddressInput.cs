using HotChocolate;

namespace Location.Api.GraphQL.Ownership;

[GraphQLName("ClaimLocationOwnershipInput")]
[GraphQLDescription("Input values for claim location ownership operations.")]
public class ClaimLocationOwnershipInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Stable identifier for this record.")]
    [GraphQLName("id")]
    public string? Id { get; set; }


    [GraphQLDescription("Unique claim code value to set on the claim location ownership request.")]
    [GraphQLName("uniqueClaimCode")]
    public string UniqueClaimCode { get; set; } = string.Empty;


    [GraphQLDescription("Identifier of the organization to which the request applies.")]
    [GraphQLName("organizationId")]
    public string? OrganizationId { get; set; }


    [GraphQLDescription("Organization custom domain used to scope the request.")]
    [GraphQLName("organizationCustomDomain")]
    public string? OrganizationCustomDomain { get; set; }
}
