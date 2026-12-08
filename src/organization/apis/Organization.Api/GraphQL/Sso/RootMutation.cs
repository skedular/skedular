using HotChocolate;
using HotChocolate.Types;
using Organization.Api.GraphQL.Organization;
using Organization.Api.Mappers;
using Organization.Api.Services;

namespace Organization.Api.GraphQL.Sso;

[MutationType]
[GraphQLDescription("Organization GraphQL mutation operations.")]
public class RootMutation(IGraphQlMapper graphQlMapper)
{
    [UseResolverScope]
    [GraphQLDescription("Updates organization sso settings and returns the updated result with any validation errors.")]
    public async Task<OrganizationPayload> UpdateOrganizationSsoSettingsAsync(
        [GraphQLDescription("Input values for the updateOrganizationSsoSettings operation.")]
        UpdateOrganizationSsoSettingsInput input,
        [Service]
        IOrganizationSsoService organizationSsoService,
        CancellationToken cancellationToken) =>
        new()
        {
            ClientMutationId = input.ClientMutationId,
            Organization = graphQlMapper.MapTo(await organizationSsoService.UpdatePatchAsync(graphQlMapper.MapTo(input), cancellationToken))!,
        };

    [UseResolverScope]
    [GraphQLDescription("Removes organization sso settings and returns the updated result with any validation errors.")]
    public async Task<OrganizationPayload> RemoveOrganizationSsoSettingsAsync(
        [GraphQLDescription("Input values for the removeOrganizationSsoSettings operation.")]
        RemoveOrganizationSsoSettingsInput input,
        [Service]
        IOrganizationSsoService organizationSsoService,
        CancellationToken cancellationToken) =>
        new()
        {
            ClientMutationId = input.ClientMutationId,
            Organization = graphQlMapper.MapTo(
                await organizationSsoService.RemoveAsync(input.OrganizationId, input.OrganizationCustomDomain, cancellationToken))!,
        };
}
