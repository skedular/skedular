using Customer.Shared.Models;
using HotChocolate;

namespace Customer.Api.GraphQL.Feedback;

[GraphQLName("SubmitCustomerFeedbackInput")]
[GraphQLDescription("Feedback channel and message submitted by the signed-in customer.")]
public class SubmitCustomerFeedbackInput
{
    [GraphQLName("clientMutationId")]
    [GraphQLDescription("The client-provided identifier echoed in the mutation payload, if supplied.")]
    public string? ClientMutationId { get; set; }

    [GraphQLName("id")]
    [GraphQLDescription("The identifier of the customer, billing record, payment method, or key targeted by this input.")]
    public string? Id { get; set; }

    [GraphQLName("feedbackContent")]
    [GraphQLDescription("The feedback message to submit.")]
    public string FeedbackContent { get; set; } = string.Empty;

    [GraphQLName("channel")]
    [GraphQLDescription("The channel through which the feedback is being submitted.")]
    public FeedbackChannelType Channel { get; set; }
}
