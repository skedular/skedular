using HotChocolate;

namespace Organization.Api.GraphQL.Tag;

[GraphQLName("ZoneOrganizationTagWhereInput")]
[GraphQLDescription("Input values for zone organization tag where operations.")]
public class ZoneOrganizationTagWhereInput
{
    [GraphQLDescription("Text that must appear in the record name.")]
    [GraphQLName("nameContains")]
    public string? NameContains { get; set; }
}
