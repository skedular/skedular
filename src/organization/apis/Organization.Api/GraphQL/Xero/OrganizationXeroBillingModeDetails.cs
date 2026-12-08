using Api.Shared.Services.Models;
using HotChocolate;

namespace Organization.Api.GraphQL.Xero;

[GraphQLName("OrganizationXeroBillingModeDetails")]
[GraphQLDescription("Organization xero billing mode value and display label.")]
public class OrganizationXeroBillingModeDetails
{
    [GraphQLDescription("Classification used to distinguish this organization xero billing mode.")]
    [GraphQLName("type")]
    public OrganizationXeroBillingMode Type { get; set; }


    [GraphQLDescription("Display name shown for the organization xero billing mode.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;
}
