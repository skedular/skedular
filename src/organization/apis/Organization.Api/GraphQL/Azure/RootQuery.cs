using HotChocolate;
using HotChocolate.Types;
using Organization.Api.GraphQL.Organization;
using Organization.Api.Mappers;
using Organization.Api.Services;

namespace Organization.Api.GraphQL.Azure;

[QueryType]
[GraphQLDescription("Organization GraphQL query operations.")]
public class RootQuery(IGraphQlMapper graphQlMapper)
{
    [UseResolverScope]
    [GraphQLDescription("Indicates whether azure tenant installed is enabled for the current organization.")]
    public async Task<bool> IsAzureTenantInstalledAsync([Service] IAzureTenantService azureTenantService, CancellationToken cancellationToken) =>
        await azureTenantService.DoesTenantExistAsync(cancellationToken);

    [UseResolverScope]
    [GraphQLDescription("Returns azure tenant admin consent url using the supplied identifiers and current caller access.")]
    public async Task<string> AzureTenantAdminConsentUrlAsync(
        [Service]
        IAzureTenantService azureTenantService,
        CancellationToken cancellationToken) =>
        await azureTenantService.GenerateAdminConsentUrlAsync(cancellationToken);

    [UseResolverScope]
    [GraphQLDescription("Returns azure tenant organization using the supplied identifiers and current caller access.")]
    public async Task<OrganizationDetails?> AzureTenantOrganizationAsync(
        [Service]
        IOrganizationService organizationService,
        CancellationToken cancellationToken) =>
        graphQlMapper.MapTo(await organizationService.GetByAzureTenantAsync(cancellationToken));
}
