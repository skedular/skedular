using HotChocolate;

namespace Organization.Api.GraphQL.Member;

[GraphQLName("OrganizationMemberWhereInput")]
[GraphQLDescription("Input values for organization member where operations.")]
public class OrganizationMemberWhereInput
{
    [GraphQLDescription("Text that must appear in the record name.")]
    [GraphQLName("nameContains")]
    public string? NameContains { get; set; }


    [GraphQLDescription("Customer id value to set on the organization member where request.")]
    [GraphQLName("customerId")]
    public string? CustomerId { get; set; }
}
