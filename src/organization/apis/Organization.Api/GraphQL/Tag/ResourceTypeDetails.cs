using Api.Shared.Services.Models;
using HotChocolate;

namespace Organization.Api.GraphQL.Tag;

[GraphQLName("OrganizationTagTypeDetails")]
[GraphQLDescription("Organization tag type value and display label.")]
public class OrganizationTagTypeDetails
{
    [GraphQLDescription("Classification used to distinguish this organization tag type.")]
    [GraphQLName("type")]
    public OrganizationTagType Type { get; set; }


    [GraphQLDescription("Display name shown for the organization tag type.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;
}
