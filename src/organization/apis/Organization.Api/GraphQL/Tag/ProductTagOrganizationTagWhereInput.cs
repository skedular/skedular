using HotChocolate;

namespace Organization.Api.GraphQL.Tag;

[GraphQLName("ProductTagOrganizationTagWhereInput")]
[GraphQLDescription("Input values for product tag organization tag where operations.")]
public class ProductTagOrganizationTagWhereInput
{
    [GraphQLDescription("Text that must appear in the record name.")]
    [GraphQLName("nameContains")]
    public string? NameContains { get; set; }
}
