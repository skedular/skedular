using Enterprise.Shared.Version;
using HotChocolate;
using HotChocolate.Types;
using Version = Enterprise.Shared.GraphQL.Types.Version;

namespace Booking.Api.GraphQL;

[QueryType]
[GraphQLDescription("Queries for bookings, refunds, entitlements, subscriptions, payments, and resource availability.")]
public class RootQuery(IVersionService versionService)
{
    [GraphQLDescription("Returns the deployed Booking API version.")]
    public Version BookingVersion()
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
