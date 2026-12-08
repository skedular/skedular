using Enterprise.Shared.Sanitization;
using HotChocolate;
using HotChocolate.Types;
using Organization.Api.Mappers;
using Organization.Api.Services;

namespace Organization.Api.GraphQL.Member;

[MutationType]
[GraphQLDescription("Organization GraphQL mutation operations.")]
public class RootMutation(IGraphQlMapper graphQlMapper)
{
    [UseResolverScope]
    [GraphQLDescription("Changes organization member role and returns the updated result with any validation errors.")]
    public async Task<OrganizationMemberDetailsPayload> ChangeOrganizationMemberRoleAsync(
        [GraphQLDescription("Input values for the changeOrganizationMemberRole operation.")]
        ChangeOrganizationMemberRoleInput input,
        [Service]
        IOrganizationMemberService organizationMemberService,
        CancellationToken cancellationToken) =>
        new()
        {
            ClientMutationId = input.ClientMutationId,
            Member = graphQlMapper.MapTo(await organizationMemberService.ChangeRoleAsync(input.Id, input.Role, cancellationToken)),
        };

    [UseResolverScope]
    [GraphQLDescription("Changes organization members status and returns the updated result with any validation errors.")]
    public async Task<OrganizationMembersDetailsPayload> ChangeOrganizationMembersStatusAsync(
        [GraphQLDescription("Input values for the changeOrganizationMembersStatus operation.")]
        ChangeOrganizationMembersStatusInput input,
        [Service]
        IOrganizationMemberService organizationMemberService,
        CancellationToken cancellationToken)
    {
        var organizationMembers =
            await organizationMemberService.ChangeStatusAsync([.. input.Ids.RemoveInvalidIds()], input.Status, cancellationToken);
        return new OrganizationMembersDetailsPayload
        {
            ClientMutationId = input.ClientMutationId,
            Members = [.. organizationMembers.Select(graphQlMapper.MapTo)],
        };
    }

    [UseResolverScope]
    [GraphQLDescription("Removes organization members and returns the updated result with any validation errors.")]
    public async Task<OrganizationMembersDetailsPayload> RemoveOrganizationMembersAsync(
        [GraphQLDescription("Input values for the removeOrganizationMembers operation.")]
        RemoveOrganizationMembersInput input,
        [Service]
        IOrganizationMemberService organizationMemberService,
        CancellationToken cancellationToken)
    {
        var organizationMembers = await organizationMemberService.RemoveAsync([.. input.Ids.RemoveInvalidIds()], cancellationToken);
        return new OrganizationMembersDetailsPayload
        {
            ClientMutationId = input.ClientMutationId,
            Members = [.. organizationMembers.Select(graphQlMapper.MapTo)],
        };
    }

    [UseResolverScope]
    [GraphQLDescription("Processes organization member onboarding and returns the updated result with any validation errors.")]
    public async Task<OrganizationMemberPayload> CompleteOrganizationMemberOnboardingAsync(
        [GraphQLDescription("Input values for the completeOrganizationMemberOnboarding operation.")]
        CompleteOrganizationMemberOnboardingInput input,
        [Service]
        IOrganizationMemberService organizationMemberService,
        CancellationToken cancellationToken)
    {
        await organizationMemberService.CompleteOrganizationMemberOnboardingAsync(
            input.OrganizationId,
            input.OrganizationCustomDomain,
            cancellationToken);
        return new OrganizationMemberPayload
        {
            ClientMutationId = input.ClientMutationId,
        };
    }
}
