using HotChocolate;

namespace Organization.Api.GraphQL.Invitation;

[GraphQLName("InviteCustomersToJoinOrganizationInput")]
[GraphQLDescription("Input values for invite customers to join organization operations.")]
public class InviteCustomersToJoinOrganizationInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Identifier of the organization to which the request applies.")]
    [GraphQLName("organizationId")]
    public string? OrganizationId { get; set; }


    [GraphQLDescription("Organization custom domain used to scope the request.")]
    [GraphQLName("organizationCustomDomain")]
    public string? OrganizationCustomDomain { get; set; }


    [GraphQLDescription("Emails value to set on the invite customers to join organization request.")]
    [GraphQLName("emails")]
    public IEnumerable<string> Emails { get; set; } = [];
}
