using HotChocolate;

namespace Customer.Api.GraphQL.Settings;

[GraphQLName("CompleteOrganizationOnboardingInput")]
[GraphQLDescription("Client mutation metadata for completing organization onboarding.")]
public class CompleteOrganizationOnboardingInput
{
    [GraphQLName("clientMutationId")]
    [GraphQLDescription("The client-provided identifier echoed in the mutation payload, if supplied.")]
    public string? ClientMutationId { get; set; }
}
