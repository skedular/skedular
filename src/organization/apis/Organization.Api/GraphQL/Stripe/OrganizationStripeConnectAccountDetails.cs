using Enterprise.Shared.GraphQL.Types;
using HotChocolate;
using Organization.Api.GraphQL.Organization;

namespace Organization.Api.GraphQL.Stripe;

[GraphQLName("OrganizationStripeConnectAccountDetails")]
[GraphQLDescription("Detailed information about organization stripe connect account.")]
public class OrganizationStripeConnectAccountDetails : Node
{
    [GraphQLDescription("Whether the organization stripe connect account is the default selection.")]
    [GraphQLName("isDefault")]
    public bool IsDefault { get; set; }


    [GraphQLDescription("Display name shown for the organization stripe connect account.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;


    [GraphQLDescription("Charges enabled for the organization stripe connect account.")]
    [GraphQLName("chargesEnabled")]
    public bool ChargesEnabled { get; set; }


    [GraphQLDescription("Payouts enabled for the organization stripe connect account.")]
    [GraphQLName("payoutsEnabled")]
    public bool PayoutsEnabled { get; set; }


    [GraphQLDescription("Classification used to distinguish this organization stripe connect account.")]
    [GraphQLName("type")]
    public string Type { get; set; } = string.Empty;


    [GraphQLDescription("Country in which the organization stripe connect account is located.")]
    [GraphQLName("country")]
    public string? Country { get; set; } = string.Empty;


    [GraphQLDescription("Default currency for the organization stripe connect account.")]
    [GraphQLName("defaultCurrency")]
    public string? DefaultCurrency { get; set; } = string.Empty;


    [GraphQLDescription("Business type for the organization stripe connect account.")]
    [GraphQLName("businessType")]
    public string? BusinessType { get; set; } = string.Empty;


    [GraphQLDescription("Company name for the organization stripe connect account.")]
    [GraphQLName("companyName")]
    public string? CompanyName { get; set; }


    [GraphQLDescription("URL associated with the organization stripe connect account.")]
    [GraphQLName("url")]
    public string? Url { get; set; }


    [GraphQLDescription("Support url for the organization stripe connect account.")]
    [GraphQLName("supportUrl")]
    public string? SupportUrl { get; set; }


    [GraphQLDescription("Contact email for the organization stripe connect account.")]
    [GraphQLName("contactEmail")]
    public string? ContactEmail { get; set; }


    [GraphQLDescription("Contact phone for the organization stripe connect account.")]
    [GraphQLName("contactPhone")]
    public string? ContactPhone { get; set; }


    [GraphQLDescription("Details submitted for the organization stripe connect account.")]
    [GraphQLName("detailsSubmitted")]
    public bool DetailsSubmitted { get; set; }


    [GraphQLDescription("Capabilities transfers for the organization stripe connect account.")]
    [GraphQLName("capabilitiesTransfers")]
    public string CapabilitiesTransfers { get; set; } = string.Empty;


    [GraphQLDescription("Capabilities card payments for the organization stripe connect account.")]
    [GraphQLName("capabilitiesCardPayments")]
    public string CapabilitiesCardPayments { get; set; } = string.Empty;


    [GraphQLDescription("Onboarding url for the organization stripe connect account.")]
    [GraphQLName("onboardingUrl")]
    public string OnboardingUrl { get; set; } = string.Empty;


    [GraphQLDescription("Is onboarding completed for the organization stripe connect account.")]
    [GraphQLName("isOnboardingCompleted")]
    public bool IsOnboardingCompleted { get; set; }


    [GraphQLDescription("Is authorized for the organization stripe connect account.")]
    [GraphQLName("isAuthorized")]
    public bool IsAuthorized { get; set; }


    [GraphQLDescription("Organization that owns or scopes the organization stripe connect account.")]
    [GraphQLName("organization")]
    public OrganizationDetails Organization { get; set; } = new();
}
