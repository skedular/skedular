using Enterprise.Shared.Version;
using HotChocolate;
using HotChocolate.Types;
using Version = Enterprise.Shared.GraphQL.Types.Version;

namespace MsTeams.Api.GraphQL;

[QueryType]
[GraphQLDescription("Microsoft Teams integration queries, including deployed service version information.")]
public class RootQuery(IVersionService versionService)
{
    [GraphQLDescription("Returns the deployed Microsoft Teams API version as major, minor, build, and revision components.")]
    public Version MsTeamsVersion()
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
