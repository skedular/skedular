using Api.Shared.Services.Models;
using HotChocolate;

namespace Organization.Api.GraphQL.Organization;

[GraphQLName("MyOrganizationDetails")]
[GraphQLDescription("Detailed information about my organization.")]
public class MyOrganizationDetails
{
    [GraphQLDescription("Stable identifier of the organization.")]
    [GraphQLName("uniqueId")]
    public string Id { get; set; } = string.Empty;


    [GraphQLDescription("Custom domain configured for the my organization.")]
    [GraphQLName("customDomain")]
    public string? CustomDomain { get; set; }


    [GraphQLDescription("Display name shown for the my organization.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;


    [GraphQLDescription("Website for the my organization.")]
    [GraphQLName("website")]
    public string? Website { get; set; }


    [GraphQLDescription("Customer facing terms and conditions url for the my organization.")]
    [GraphQLName("customerFacingTermsAndConditionsUrl")]
    public string? CustomerFacingTermsAndConditionsUrl { get; set; }


    [GraphQLDescription("Logo url for the my organization.")]
    [GraphQLName("logoUrl")]
    public string? LogoUrl { get; set; }


    [GraphQLDescription("Classification used to distinguish this my organization.")]
    [GraphQLName("type")]
    public OrganizationTypeDetails Type { get; set; } = new();


    [GraphQLDescription("Contact email for the my organization.")]
    [GraphQLName("contactEmail")]
    public string? ContactEmail { get; set; }


    [GraphQLDescription("Contact phone for the my organization.")]
    [GraphQLName("contactPhone")]
    public string? ContactPhone { get; set; }


    [GraphQLDescription("Is my onboarding done for the my organization.")]
    [GraphQLName("isMyOnboardingDone")]
    public bool IsMyOnboardingDone { get; set; }


    [GraphQLDescription("Images displayed for the my organization listing.")]
    [GraphQLName("featureImages")]
    public IEnumerable<CdnImageFile> FeatureImages { get; set; } = [];
}
