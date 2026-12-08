using HotChocolate;
using HotChocolate.Types;

namespace Team.Api.GraphQL.Member;

[GraphQLName("TeamOrganizationMemberDetails")]
[GraphQLDescription("Organization membership details associated with a team member.")]
public class TeamOrganizationMemberDetails
{
    [GraphQLName("uniqueId")]
    [GraphQLDescription("Unique identifier of the organization membership.")]
    public string UniqueId { get; set; } = string.Empty;

    [GraphQLName("customerId")]
    public string CustomerId { get; set; } = string.Empty;
}

[ObjectType<TeamOrganizationMemberDetails>]
public static partial class TeamOrganizationMemberDetailsType
{
    static partial void Configure(IObjectTypeDescriptor<TeamOrganizationMemberDetails> descriptor) => descriptor.Ignore(item => item.CustomerId);

    [GraphQLDescription("Customer associated with the organization membership.")]
    public static CustomerDetails GetCustomer([Parent] TeamOrganizationMemberDetails item) => new(item.CustomerId);
}
