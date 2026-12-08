using Enterprise.Shared.GraphQL.Types;
using HotChocolate;
using HotChocolate.Types;

namespace Organization.Api.GraphQL.Member;

[GraphQLName("OrganizationMemberDetails")]
[GraphQLDescription("Detailed information about organization member.")]
public class OrganizationMemberDetails : Node
{
    [GraphQLDescription("Role for the organization member.")]
    [GraphQLName("role")]
    public OrganizationMemberRoleDetails Role { get; set; } = new();


    [GraphQLDescription("Current lifecycle status of the organization member.")]
    [GraphQLName("status")]
    public OrganizationMemberStatusDetails Status { get; set; } = new();


    [GraphQLDescription("Is organization onboarding done for the organization member.")]
    [GraphQLName("isOrganizationOnboardingDone")]
    public bool IsOrganizationOnboardingDone { get; set; }

    [GraphQLName("customerId")]
    public string CustomerId { get; set; } = string.Empty;
}

[ObjectType<OrganizationMemberDetails>]
public static partial class OrganizationMemberDetailsType
{
    static partial void Configure(IObjectTypeDescriptor<OrganizationMemberDetails> descriptor) => descriptor.Ignore(item => item.CustomerId);

    [GraphQLDescription("Returns customer for this OrganizationMember.")]
    public static CustomerDetails GetCustomer([Parent] OrganizationMemberDetails item)
        => new(item.CustomerId);
}
