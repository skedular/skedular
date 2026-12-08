using Api.Shared.Services.Models;
using HotChocolate;
using Organization.Api.GraphQL.PhysicalAddress;
using Organization.Api.Models;

namespace Organization.Api.GraphQL.Organization;

[GraphQLName("UpdateOrganizationInput")]
[GraphQLDescription("Input values for update organization operations.")]
public class UpdateOrganizationInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Stable identifier for this record.")]
    [GraphQLName("id")]
    public string? Id { get; set; }


    [GraphQLDescription("Custom domain value to set on the update organization request.")]
    [GraphQLName("customDomain")]
    public string? CustomDomain { get; set; }


    [GraphQLDescription("Fields to update; omitted fields retain their current values.")]
    [GraphQLName("fieldsToUpdate")]
    public IEnumerable<OrganizationPatchField> FieldsToUpdate { get; set; } = [];


    [GraphQLDescription("Display name to assign to the record.")]
    [GraphQLName("name")]
    public string? Name { get; set; }


    [GraphQLDescription("Website value to set on the update organization request.")]
    [GraphQLName("website")]
    public string? Website { get; set; }


    [GraphQLDescription("Logo url value to set on the update organization request.")]
    [GraphQLName("logoUrl")]
    public string? LogoUrl { get; set; }


    [GraphQLDescription("Customer facing terms and conditions url value to set on the update organization request.")]
    [GraphQLName("customerFacingTermsAndConditionsUrl")]
    public string? CustomerFacingTermsAndConditionsUrl { get; set; }


    [GraphQLDescription("Billing cycle value to set on the update organization request.")]
    [GraphQLName("billingCycle")]
    public OrganizationBillingCycle? BillingCycle { get; set; }


    [GraphQLDescription("Invoice due in days value to set on the update organization request.")]
    [GraphQLName("invoiceDueInDays")]
    public int? InvoiceDueInDays { get; set; }


    [GraphQLDescription("Contact email value to set on the update organization request.")]
    [GraphQLName("contactEmail")]
    public string? ContactEmail { get; set; }


    [GraphQLDescription("Contact phone value to set on the update organization request.")]
    [GraphQLName("contactPhone")]
    public string? ContactPhone { get; set; }


    [GraphQLDescription("Refund notification emails value to set on the update organization request.")]
    [GraphQLName("refundNotificationEmails")]
    public IEnumerable<string>? RefundNotificationEmails { get; set; }


    [GraphQLDescription("Industry sub category ids value to set on the update organization request.")]
    [GraphQLName("industrySubCategoryIds")]
    public IEnumerable<string>? IndustrySubCategoryIds { get; set; }


    [GraphQLDescription("Images to show on the public listing.")]
    [GraphQLName("featureImages")]
    public IEnumerable<CdnImageFile>? FeatureImages { get; set; }


    [GraphQLDescription("Marketplace listing metadata value to set on the update organization request.")]
    [GraphQLName("marketplaceListingMetadata")]
    public ListingMetadata? MarketplaceListingMetadata { get; set; }


    [GraphQLDescription("Physical address value to set on the update organization request.")]
    [GraphQLName("physicalAddress")]
    public OrganizationPhysicalAddressPatchInput? PhysicalAddress { get; set; }
}
