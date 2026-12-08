using Customer.Api.Services;
using Enterprise.Shared.Version;
using HotChocolate;
using HotChocolate.Types;
using Version = Enterprise.Shared.GraphQL.Types.Version;

namespace Customer.Api.GraphQL;

[QueryType]
[GraphQLDescription("Customer readiness and service metadata queries.")]
public class RootQuery(IVersionService versionService)
{
    [GraphQLDescription("Returns the deployed Customer API version as major, minor, build, and revision components.")]
    public Version CustomerVersion()
    {
        var version = versionService.GetVersion();

        return new Version
        {
            Major = version.Major,
            Minor = version.Minor,
            Build = version.Build,
            Revision = version.Revision,
        };
    }

    [UseResolverScope]
    [GraphQLDescription("Indicates whether the signed-in customer's required cross-domain profile data is synchronized and available.")]
    public async Task<bool> CustomerReadinessSyncedAsync(
        [Service]
        ICustomerReadinessAccessService customerReadinessAccessService,
        CancellationToken cancellationToken) =>
        await customerReadinessAccessService.IsReadyAsync(cancellationToken);
}
