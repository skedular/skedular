using HotChocolate;

namespace Customer.Api.GraphQL.Settings;

[GraphQLName("CompletePreferredLocationOnboardingInput")]
public class CompletePreferredLocationOnboardingInput
{
    [GraphQLName("clientMutationId")]
    [GraphQLDescription("The client-provided identifier echoed in the mutation payload, if supplied.")]
    public string? ClientMutationId { get; set; }
}
