using Api.Shared.Services.Models;
using HotChocolate;

namespace Location.Shared.Models;

[GraphQLDescription("Additional metadata associated with a location.")]
public record LocationExtraMetadata(
    [property: GraphQLDescription("Contact information displayed for the location.")]
    ContactDetails? ContactDetails,
    [property: GraphQLDescription("Floor area range of the location.")]
    AreaRange? AreaRange,
    [property: GraphQLDescription("Maximum occupancy of the location.")]
    PeopleCapacity? PeopleCapacity,
    [property: GraphQLDescription("Public website for the location.")]
    string? Website,
    [property: GraphQLDescription("Image URLs associated with the location.")]
    IReadOnlyList<string>? RelatedImageLinks,
    [property: GraphQLDescription("Video URLs associated with the location.")]
    IReadOnlyList<string>? RelatedVideoLinks,
    [property: GraphQLDescription("Additional links associated with the location.")]
    IReadOnlyList<string>? OtherLinks);
