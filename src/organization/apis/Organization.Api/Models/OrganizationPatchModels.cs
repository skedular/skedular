using Api.Shared.Services.Models;
using HotChocolate;
using Organization.Shared.Models;

namespace Organization.Api.Models;

[GraphQLName("OrganizationPatchField")]
[GraphQLDescription("Detailed information about organization patch field.")]
public enum OrganizationPatchField
{
    [GraphQLDescription("Name.")]
    Name,

    [GraphQLDescription("Custom domain.")]
    CustomDomain,

    [GraphQLDescription("Website.")]
    Website,

    [GraphQLDescription("Logo url.")]
    LogoUrl,

    [GraphQLDescription("Customer facing terms and conditions url.")]
    CustomerFacingTermsAndConditionsUrl,

    [GraphQLDescription("Billing cycle.")]
    BillingCycle,

    [GraphQLDescription("Invoice due in days.")]
    InvoiceDueInDays,

    [GraphQLDescription("Contact email.")]
    ContactEmail,

    [GraphQLDescription("Contact phone.")]
    ContactPhone,

    [GraphQLDescription("Refund notification emails.")]
    RefundNotificationEmails,

    [GraphQLDescription("Industry sub categories.")]
    IndustrySubCategories,

    [GraphQLDescription("Feature images.")]
    FeatureImages,

    [GraphQLDescription("Marketplace listing metadata.")]
    MarketplaceListingMetadata,

    [GraphQLDescription("Physical address.")]
    PhysicalAddress,
}

public record OrganizationPatchRequest(
    string? Id,
    string? CustomDomain,
    IReadOnlySet<OrganizationPatchField> FieldsToUpdate,
    string? Name,
    string? Website = null,
    string? LogoUrl = null,
    string? CustomerFacingTermsAndConditionsUrl = null,
    OrganizationBillingCycle? BillingCycle = null,
    int? InvoiceDueInDays = null,
    string? ContactEmail = null,
    string? ContactPhone = null,
    IReadOnlyList<string>? RefundNotificationEmails = null,
    IReadOnlyList<string>? IndustrySubCategoryIds = null,
    IReadOnlyList<CdnImageFile>? FeatureImages = null,
    ListingMetadata? MarketplaceListingMetadata = null,
    OrganizationPhysicalAddress? PhysicalAddress = null)
{
    public IReadOnlyList<string> RefundNotificationEmails { get; set; } = RefundNotificationEmails ?? [];
    public IReadOnlyList<string> IndustrySubCategoryIds { get; set; } = IndustrySubCategoryIds ?? [];
    public IReadOnlyList<CdnImageFile> FeatureImages { get; set; } = FeatureImages ?? [];
}

public record OrganizationPatchResult(Shared.Models.Organization Organization);
