using HotChocolate;
using Organization.Shared.Models.PricingCatalog;

namespace Organization.Api.GraphQL.Pricing;

[GraphQLName("PricingCatalogVersionDetails")]
[GraphQLDescription("Detailed information about pricing catalog version.")]
public class PricingCatalogVersionDetails
{
    [GraphQLDescription("Stable code used to identify the pricing catalog version.")]
    [GraphQLName("code")]
    public string Code { get; set; } = string.Empty;


    [GraphQLDescription("Current lifecycle status of the pricing catalog version.")]
    [GraphQLName("status")]
    public PricingCatalogVersionStatus Status { get; set; }


    [GraphQLDescription("Effective from for the pricing catalog version.")]
    [GraphQLName("effectiveFrom")]
    public DateTimeOffset EffectiveFrom { get; set; }


    [GraphQLDescription("Effective until for the pricing catalog version.")]
    [GraphQLName("effectiveUntil")]
    public DateTimeOffset? EffectiveUntil { get; set; }


    [GraphQLDescription("Compatibility notes for the pricing catalog version.")]
    [GraphQLName("compatibilityNotes")]
    public string? CompatibilityNotes { get; set; }
}
