using Enterprise.Shared.GraphQL.Types;
using HotChocolate;
using HotChocolate.Types;

namespace Team.Api.GraphQL.Member;

[GraphQLName("TeamMemberDetails")]
[GraphQLDescription("A customer's membership in a team, including its role and status.")]
public class TeamMemberDetails : Node
{
    [GraphQLName("role")]
    [GraphQLDescription("Role assigned to this team member.")]
    public TeamMemberRoleDetails Role { get; set; } = new();

    [GraphQLName("status")]
    [GraphQLDescription("Current status of this team membership.")]
    public TeamMemberStatusDetails Status { get; set; } = new();

    [GraphQLName("customerId")]
    public string CustomerId { get; set; } = string.Empty;

    [GraphQLName("organizationMember")]
    [GraphQLDescription("Associated organization membership, when the customer is also an organization member.")]
    public TeamOrganizationMemberDetails? OrganizationMember { get; set; }
}

[ObjectType<TeamMemberDetails>]
public static partial class TeamMemberDetailsType
{
    static partial void Configure(IObjectTypeDescriptor<TeamMemberDetails> descriptor) => descriptor.Ignore(item => item.CustomerId);

    [GraphQLDescription("Customer who holds this team membership.")]
    public static CustomerDetails GetCustomer([Parent] TeamMemberDetails item) => new(item.CustomerId);
}
