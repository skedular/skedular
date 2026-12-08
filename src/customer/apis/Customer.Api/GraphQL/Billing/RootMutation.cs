using Customer.Api.GraphQL.Customer;
using Customer.Api.Mappers;
using Customer.Api.Models;
using Customer.Api.Services;
using HotChocolate;
using HotChocolate.Types;

namespace Customer.Api.GraphQL.Billing;

[MutationType]
public class RootMutation(IGraphQlMapper graphQlMapper)
{
    [GraphQLDescription("Adds billing contact and address details for the signed-in customer.")]
    [UseResolverScope]
    public async Task<CustomerPayload> AddMyBillingDetailsAsync(
        [GraphQLDescription("The billing contact and address details to add.")]
        AddMyBillingDetailsInput input,
        [Service]
        IBillingService billingService,
        CancellationToken cancellationToken)
    {
        var customerBillingDetails = await billingService.AddAsync(graphQlMapper.MapTo(input), cancellationToken);

        return new CustomerPayload
        {
            ClientMutationId = input.ClientMutationId,
            Customer = graphQlMapper.MapTo(customerBillingDetails),
        };
    }

    [GraphQLDescription("Updates billing contact and address details for the signed-in customer. Only fields named in fieldsToUpdate are changed.")]
    [UseResolverScope]
    public async Task<CustomerPayload> UpdateMyBillingDetailsAsync(
        [GraphQLDescription("The billing fields selected for update and their new values.")]
        UpdateMyBillingDetailsInput input,
        [Service]
        IBillingService billingService,
        CancellationToken cancellationToken)
    {
        var customerBillingDetails = await billingService.UpdateAsync(
            new CustomerBillingDetailsPatchRequest(graphQlMapper.MapTo(input), input.FieldsToUpdate),
            cancellationToken);

        return new CustomerPayload
        {
            ClientMutationId = input.ClientMutationId,
            Customer = graphQlMapper.MapTo(customerBillingDetails),
        };
    }
}
