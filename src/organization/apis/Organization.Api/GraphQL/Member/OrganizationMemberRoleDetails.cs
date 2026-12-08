using Api.Shared.Services.Models;
using HotChocolate;

namespace Organization.Api.GraphQL.Member;

[GraphQLName("OrganizationMemberRoleDetails")]
[GraphQLDescription("Organization member role value and display label.")]
public class OrganizationMemberRoleDetails
{
    [GraphQLDescription("Classification used to distinguish this organization member role.")]
    [GraphQLName("type")]
    public OrganizationMemberRole Type { get; set; }


    [GraphQLDescription("Display name shown for the organization member role.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;
}
