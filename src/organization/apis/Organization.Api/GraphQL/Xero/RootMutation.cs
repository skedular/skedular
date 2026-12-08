using HotChocolate;
using HotChocolate.Types;
using Organization.Api.GraphQL.Organization;
using Organization.Api.Mappers;
using Organization.Api.Services;

namespace Organization.Api.GraphQL.Xero;

[MutationType]
[GraphQLDescription("Organization GraphQL mutation operations.")]
public class RootMutation(IGraphQlMapper graphQlMapper)
{
    [UseResolverScope]
    [GraphQLDescription("Updates organization xero connection and returns the updated result with any validation errors.")]
    public async Task<OrganizationPayload> UpdateOrganizationXeroConnectionAsync(
        [GraphQLDescription("Input values for the updateOrganizationXeroConnection operation.")]
        UpdateOrganizationXeroConnectionInput input,
        [Service]
        IOrganizationXeroConnectionService organizationXeroConnectionService,
        CancellationToken cancellationToken) =>
        new()
        {
            ClientMutationId = input.ClientMutationId,
            Organization =
                graphQlMapper.MapTo(await organizationXeroConnectionService.UpdatePatchAsync(graphQlMapper.MapTo(input), cancellationToken))!,
        };

    [UseResolverScope]
    [GraphQLDescription("Processes organization xero connection and returns the updated result with any validation errors.")]
    public async Task<OrganizationPayload> DisconnectOrganizationXeroConnectionAsync(
        [GraphQLDescription("Input values for the disconnectOrganizationXeroConnection operation.")]
        DisconnectOrganizationXeroConnectionInput input,
        [Service]
        IOrganizationXeroConnectionService organizationXeroConnectionService,
        CancellationToken cancellationToken) =>
        new()
        {
            ClientMutationId = input.ClientMutationId,
            Organization = graphQlMapper.MapTo(await organizationXeroConnectionService.RemoveAsync(
                input.OrganizationId,
                input.OrganizationCustomDomain,
                cancellationToken))!,
        };
}
