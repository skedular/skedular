using Api.Shared.Services.Models;
using Enterprise.Shared.Version;
using HotChocolate;
using HotChocolate.Types;
using Organization.Api.GraphQL.Tag;
using Version = Enterprise.Shared.GraphQL.Types.Version;

namespace Organization.Api.GraphQL;

[QueryType]
[GraphQLDescription("Organization GraphQL query operations.")]
public class RootQuery(IVersionService versionService)
{
    [UseResolverScope]
    [GraphQLDescription("Returns the current Organization API version.")]
    public Version OrganizationVersion()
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
    [GraphQLDescription("Returns the configured booking slot size in minutes.")]
    public int BookingSlotSizeInMinutes() => OpeningHoursDetails.BookingSlotSizeInMinutes;

    [UseResolverScope]
    [GraphQLDescription("Lists the available resource types.")]
    public IEnumerable<OrganizationTagTypeDetails> ResourceTypes() =>
        OrganizationTagTypeConstants.ResourceTypes.Select(item =>
            new OrganizationTagTypeDetails
            {
                Type = item,
                Name = item.ToOrganizationTagTypeName(),
            });

    [UseResolverScope]
    [GraphQLDescription("Lists the available location space types.")]
    public IEnumerable<OrganizationTagTypeDetails> LocationSpaceTypes() =>
        OrganizationTagTypeConstants.LocationSpaceTypes.Select(item =>
            new OrganizationTagTypeDetails
            {
                Type = item,
                Name = item.ToOrganizationTagTypeName(),
            });

    [UseResolverScope]
    [GraphQLDescription("Lists email addresses that receive the latest capability announcements.")]
    public IEnumerable<string> EmailsToShowLatestCapabilities() => ["morteza.alizadeh@gmail.com", "leila.alavi78@gmail.com"];

    [UseResolverScope]
    [GraphQLDescription("Lists email addresses excluded from observability notifications.")]
    public IEnumerable<string> EmailsToIgnoreObservability() => ["morteza.alizadeh@gmail.com", "leila.alavi78@gmail.com"];
}
