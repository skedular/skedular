using Api.Shared.Services.Models;
using HotChocolate;

namespace Organization.Api.GraphQL.Organization;

[GraphQLName("OrganizationTypeDetails")]
[GraphQLDescription("Organization type value and display label.")]
public class OrganizationTypeDetails
{
    [GraphQLDescription("Classification used to distinguish this organization type.")]
    [GraphQLName("type")]
    public OrganizationType Type { get; set; }


    [GraphQLDescription("Display name shown for the organization type.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;
}
