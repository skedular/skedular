using Enterprise.Shared.Version;
using HotChocolate;
using HotChocolate.Types;
using Version = Enterprise.Shared.GraphQL.Types.Version;

namespace Location.Api.GraphQL;

[QueryType]
[GraphQLDescription("Queries for locations, floor plans, resources, analytics, and location choices.")]
public class RootQuery(IVersionService versionService)
{
    [GraphQLDescription("Returns the deployed Location API version.")]
    public Version LocationVersion()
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
}
