using HotChocolate;
using HotChocolate.Types.Relay;

namespace Customer.Api.GraphQL.Feedback;

[GraphQLName("SubmitCustomerFeedbackPayload")]
[GraphQLDescription("The identifier and client mutation metadata for submitted feedback.")]
public class SubmitCustomerFeedbackPayload
{
    [GraphQLName("id")]
    [ID]
    [GraphQLDescription("The identifier assigned to the submitted feedback.")]
    public string Id { get; set; } = string.Empty;

    [GraphQLName("clientMutationId")]
    [GraphQLDescription("The client-provided identifier returned with this mutation, if supplied.")]
    public string? ClientMutationId { get; set; }
}
