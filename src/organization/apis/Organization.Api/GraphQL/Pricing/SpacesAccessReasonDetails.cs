using Api.Shared.Services.Offering;
using HotChocolate;

namespace Organization.Api.GraphQL.Pricing;

[GraphQLName("SpacesAccessReasonDetails")]
[GraphQLDescription("Detailed information about spaces access reason.")]
public sealed class SpacesAccessReasonDetails
{
    [GraphQLDescription("Classification used to distinguish this spaces access reason.")]
    [GraphQLName("type")]
    public SpacesAccessReasonCode Type { get; set; }


    [GraphQLDescription("Display name shown for the spaces access reason.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;
}
