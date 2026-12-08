using HotChocolate;

namespace Customer.Api.GraphQL.Settings;

[GraphQLName("CustomersByPreferredLocationWhereInput")]
[GraphQLDescription("Required location and optional name criteria for searching customers by preferred location.")]
public class CustomersByPreferredLocationWhereInput
{
    [GraphQLName("locationId")]
    [GraphQLDescription("The identifier of the preferred location to match.")]
    public string LocationId { get; set; } = string.Empty;

    [GraphQLName("nameContains")]
    [GraphQLDescription("Optional text that must appear in the customer name.")]
    public string? NameContains { get; set; }
}
