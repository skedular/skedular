using Enterprise.Shared.Version;
using HotChocolate;
using HotChocolate.Types;
using Version = Enterprise.Shared.GraphQL.Types.Version;

namespace Slack.Api.GraphQL;

[QueryType]
[GraphQLDescription("Slack integration queries, including deployed service version information.")]
public class RootQuery(IVersionService versionService)
{
    [GraphQLDescription("Returns the deployed Slack API version as major, minor, build, and revision components.")]
    public Version SlackVersion()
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
