using HotChocolate;
using HotChocolate.Types;
using Organization.Api.Mappers;
using Organization.Api.Services;

namespace Organization.Api.GraphQL.Organization;

[MutationType]
[GraphQLDescription("Organization GraphQL mutation operations.")]
public class RootMutation(IGraphQlMapper graphQlMapper)
{
    [UseResolverScope]
    [GraphQLDescription("Creates organization and returns the updated result with any validation errors.")]
    public async Task<OrganizationPayload> AddOrganizationAsync(
        [GraphQLDescription("Input values for the addOrganization operation.")]
        AddOrganizationInput input,
        [Service]
        IOrganizationService organizationService,
        CancellationToken cancellationToken) =>
        new()
        {
            ClientMutationId = input.ClientMutationId,
            Organization = graphQlMapper.MapTo(await organizationService.AddAsync(graphQlMapper.MapTo(input), null, false, cancellationToken))!,
        };

    [UseResolverScope]
    [GraphQLDescription("Updates organization and returns the updated result with any validation errors.")]
    public async Task<OrganizationPayload> UpdateOrganizationAsync(
        [GraphQLDescription("Input values for the updateOrganization operation.")]
        UpdateOrganizationInput input,
        [Service]
        IOrganizationService organizationService,
        CancellationToken cancellationToken)
    {
        var result = await organizationService.UpdatePatchAsync(graphQlMapper.MapTo(input), cancellationToken);
        return new OrganizationPayload
        {
            ClientMutationId = input.ClientMutationId,
            Organization = graphQlMapper.MapTo(result.Organization)!,
        };
    }

    [UseResolverScope]
    [GraphQLDescription("Deletes organization and returns the updated result with any validation errors.")]
    public async Task<OrganizationPayload> DeleteOrganizationAsync(
        [GraphQLDescription("Input values for the deleteOrganization operation.")]
        DeleteOrganizationInput input,
        [Service]
        IOrganizationService organizationService,
        CancellationToken cancellationToken) =>
        new()
        {
            ClientMutationId = input.ClientMutationId,
            Organization = graphQlMapper.MapTo(await organizationService.DeleteAsync(input.Id, input.CustomDomain, cancellationToken))!,
        };
}
