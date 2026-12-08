using Enterprise.Shared.Version;
using HotChocolate;
using HotChocolate.Types;
using Version = Enterprise.Shared.GraphQL.Types.Version;

namespace Core.Api.GraphQL;

[QueryType]
[GraphQLDescription("Core service queries, including its deployed version information.")]
public class RootQuery(IVersionService versionService)
{
    [GraphQLDescription("Returns the deployed Core API version as major, minor, build, and revision components.")]
    public Version CoreVersion()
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
