using HotChocolate;
using HotChocolate.Types;
using Organization.Api.GraphQL.Organization;
using Organization.Api.Mappers;
using Organization.Api.Services;

namespace Organization.Api.GraphQL.TaxDetails;

[MutationType]
[GraphQLDescription("Organization GraphQL mutation operations.")]
public class RootMutation(IGraphQlMapper graphQlMapper)
{
    [UseResolverScope]
    [GraphQLDescription("Updates organization tax details and returns the updated result with any validation errors.")]
    public async Task<OrganizationPayload> UpdateOrganizationTaxDetailsAsync(
        [GraphQLDescription("Input values for the updateOrganizationTaxDetails operation.")]
        UpdateOrganizationTaxDetailsInput input,
        [Service]
        IOrganizationTaxDetailsService organizationTaxDetailsService,
        CancellationToken cancellationToken) =>
        new()
        {
            ClientMutationId = input.ClientMutationId,
            Organization = graphQlMapper.MapTo(
                await organizationTaxDetailsService.UpdatePatchAsync(graphQlMapper.MapTo(input), cancellationToken))!,
        };

    [UseResolverScope]
    [GraphQLDescription("Removes organization tax details and returns the updated result with any validation errors.")]
    public async Task<OrganizationPayload> RemoveOrganizationTaxDetailsAsync(
        [GraphQLDescription("Input values for the removeOrganizationTaxDetails operation.")]
        RemoveOrganizationTaxDetailsInput input,
        [Service]
        IOrganizationTaxDetailsService organizationTaxDetailsService,
        CancellationToken cancellationToken) =>
        new()
        {
            ClientMutationId = input.ClientMutationId,
            Organization = graphQlMapper.MapTo(await organizationTaxDetailsService.RemoveAsync(
                input.OrganizationId,
                input.OrganizationCustomDomain,
                cancellationToken))!,
        };
}
