using Api.Shared.Services.Models;
using HotChocolate;

namespace Organization.Api.GraphQL.Organization;

[GraphQLName("OrganizationBillingCycleDetails")]
[GraphQLDescription("Detailed information about organization billing cycle.")]
public class OrganizationBillingCycleDetails
{
    [GraphQLDescription("Classification used to distinguish this organization billing cycle.")]
    [GraphQLName("type")]
    public OrganizationBillingCycle Type { get; set; }


    [GraphQLDescription("Display name shown for the organization billing cycle.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;
}
