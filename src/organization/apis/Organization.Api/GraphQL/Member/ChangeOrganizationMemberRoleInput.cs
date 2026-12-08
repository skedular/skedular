using Api.Shared.Services.Models;
using HotChocolate;

// ReSharper disable ClassNeverInstantiated.Global

namespace Organization.Api.GraphQL.Member;

[GraphQLName("ChangeOrganizationMemberRoleInput")]
[GraphQLDescription("Input values for change organization member role operations.")]
public class ChangeOrganizationMemberRoleInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Stable identifier for this record.")]
    [GraphQLName("id")]
    public string Id { get; set; } = string.Empty;


    [GraphQLDescription("Role value to set on the change organization member role request.")]
    [GraphQLName("role")]
    public OrganizationMemberRole Role { get; set; }
}
