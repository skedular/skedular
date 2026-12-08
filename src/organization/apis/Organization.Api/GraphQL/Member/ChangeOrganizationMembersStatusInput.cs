using Api.Shared.Services.Models;
using HotChocolate;

namespace Organization.Api.GraphQL.Member;

[GraphQLName("ChangeOrganizationMembersStatusInput")]
[GraphQLDescription("Input values for change organization members status operations.")]
public class ChangeOrganizationMembersStatusInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Identifiers of the records to include in the operation.")]
    [GraphQLName("ids")]
    public IEnumerable<string> Ids { get; set; } = [];


    [GraphQLDescription("Lifecycle status used to filter or update the record.")]
    [GraphQLName("status")]
    public OrganizationMemberStatus Status { get; set; }
}
