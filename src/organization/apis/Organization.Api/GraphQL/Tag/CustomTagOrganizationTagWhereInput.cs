using HotChocolate;

namespace Organization.Api.GraphQL.Tag;

[GraphQLName("CustomTagOrganizationTagWhereInput")]
[GraphQLDescription("Input values for custom tag organization tag where operations.")]
public class CustomTagOrganizationTagWhereInput
{
    [GraphQLDescription("Text that must appear in the record name.")]
    [GraphQLName("nameContains")]
    public string? NameContains { get; set; }
}
