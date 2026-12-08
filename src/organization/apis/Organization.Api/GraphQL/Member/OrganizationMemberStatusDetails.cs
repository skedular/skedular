using Api.Shared.Services.Models;
using HotChocolate;

namespace Organization.Api.GraphQL.Member;

[GraphQLName("OrganizationMemberStatusDetails")]
[GraphQLDescription("Organization member status value and display label.")]
public class OrganizationMemberStatusDetails
{
    [GraphQLDescription("Classification used to distinguish this organization member status.")]
    [GraphQLName("type")]
    public OrganizationMemberStatus Type { get; set; }


    [GraphQLDescription("Display name shown for the organization member status.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;
}
