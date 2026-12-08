using HotChocolate;

namespace Organization.Api.GraphQL.BankAccount;

[GraphQLName("OrganizationBankAccountWhereInput")]
[GraphQLDescription("Input values for organization bank account where operations.")]
public class OrganizationBankAccountWhereInput
{
    [GraphQLDescription("Organization custom domain used to scope the request.")]
    [GraphQLName("organizationCustomDomain")]
    public string OrganizationCustomDomain { get; set; } = string.Empty;


    [GraphQLDescription("Text that must appear in the record name.")]
    [GraphQLName("nameContains")]
    public string? NameContains { get; set; }


    [GraphQLDescription("Onboarding completed value to set on the organization bank account where request.")]
    [GraphQLName("onboardingCompleted")]
    public bool? OnboardingCompleted { get; set; }
}
