using HotChocolate;

namespace Organization.Api.GraphQL.Organization;

[GraphQLName("OrganizationWhereInput")]
[GraphQLDescription("Input values for organization where operations.")]
public class OrganizationWhereInput
{
    [GraphQLDescription("Text that must appear in the record name.")]
    [GraphQLName("nameContains")]
    public string? NameContains { get; set; }
}
