using HotChocolate;

namespace Api.Shared.Services.Models;

[GraphQLDescription("Minimum and maximum people capacity for a location.")]
public record PeopleCapacity(
    [property: GraphQLDescription("Minimum number of people the location can accommodate.")]
    string From,
    [property: GraphQLDescription("Maximum number of people the location can accommodate.")]
    string To);
