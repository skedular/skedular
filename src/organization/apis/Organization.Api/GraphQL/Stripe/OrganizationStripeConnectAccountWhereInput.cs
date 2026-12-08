using HotChocolate;

namespace Organization.Api.GraphQL.Stripe;

[GraphQLName("OrganizationStripeConnectAccountWhereInput")]
[GraphQLDescription("Input values for organization stripe connect account where operations.")]
public class OrganizationStripeConnectAccountWhereInput
{
    [GraphQLDescription("Identifier of the organization to which the request applies.")]
    [GraphQLName("organizationId")]
    public string? OrganizationId { get; set; }


    [GraphQLDescription("Organization custom domain used to scope the request.")]
    [GraphQLName("organizationCustomDomain")]
    public string? OrganizationCustomDomain { get; set; }


    [GraphQLDescription("Text that must appear in the record name.")]
    [GraphQLName("nameContains")]
    public string? NameContains { get; set; }


    [GraphQLDescription("Onboarding completed value to set on the organization stripe connect account where request.")]
    [GraphQLName("onboardingCompleted")]
    public bool? OnboardingCompleted { get; set; }
}
