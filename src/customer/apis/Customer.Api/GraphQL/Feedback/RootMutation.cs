using Customer.Api.Mappers;
using Customer.Api.Services;
using HotChocolate;
using HotChocolate.Types;

namespace Customer.Api.GraphQL.Feedback;

[MutationType]
public class RootMutation(IGraphQlMapper graphQlMapper)
{
    [GraphQLDescription("Submits feedback from the signed-in customer with the selected channel and feedback content.")]
    [UseResolverScope]
    public async Task<SubmitCustomerFeedbackPayload> SubmitCustomerFeedbackAsync(
        [GraphQLDescription("The feedback message and channel to submit.")]
        SubmitCustomerFeedbackInput input,
        [Service]
        ICustomerFeedbackService customerFeedbackService,
        CancellationToken cancellationToken)
    {
        var customerFeedback = await customerFeedbackService.SubmitFeedbackAsync(graphQlMapper.MapTo(input), cancellationToken);
        return new SubmitCustomerFeedbackPayload
        {
            ClientMutationId = input.ClientMutationId,
            Id = customerFeedback.Id,
        };
    }
}
