using HotChocolate;
using HotChocolate.Types;
using Organization.Api.GraphQL.Organization;
using Organization.Api.Mappers;
using Organization.Api.Services;

namespace Organization.Api.GraphQL.Billing;

[MutationType]
[GraphQLDescription("Organization GraphQL mutation operations.")]
public class RootMutation(IGraphQlMapper graphQlMapper)
{
    [UseResolverScope]
    [GraphQLDescription("Updates organization billing details and returns the updated result with any validation errors.")]
    public async Task<OrganizationPayload> UpdateOrganizationBillingDetailsAsync(
        [GraphQLDescription("Input values for the updateOrganizationBillingDetails operation.")]
        UpdateOrganizationBillingDetailsInput input,
        [Service]
        IOrganizationBillingService organizationBillingService,
        CancellationToken cancellationToken)
    {
        var organizationBillingDetails = await organizationBillingService.UpdatePatchAsync(graphQlMapper.MapTo(input), cancellationToken);

        return new OrganizationPayload
        {
            ClientMutationId = input.ClientMutationId,
            Organization = graphQlMapper.MapTo(organizationBillingDetails)!,
        };
    }
}
