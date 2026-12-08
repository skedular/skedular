using HotChocolate;

namespace Api.Shared.Services.Models;

[GraphQLDescription("Minimum and maximum area measurements in square meters.")]
public record AreaRange(
    [property: GraphQLDescription("Minimum area in square meters.")]
    string FromInSqm,
    [property: GraphQLDescription("Maximum area in square meters.")]
    string ToInSqm);
