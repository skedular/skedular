using Api.Shared.Services.Offering;
using HotChocolate;

namespace Organization.Api.GraphQL.Pricing;

[GraphQLName("SpacesSubscriptionStatusDetails")]
[GraphQLDescription("Spaces subscription status value and display label.")]
public sealed class SpacesSubscriptionStatusDetails
{
    [GraphQLDescription("Classification used to distinguish this spaces subscription status.")]
    [GraphQLName("type")]
    public SpacesSubscriptionStatus Type { get; set; }


    [GraphQLDescription("Display name shown for the spaces subscription status.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;
}
