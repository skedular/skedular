using Enterprise.Shared.Sanitization;
using HotChocolate;
using HotChocolate.Types;
using Team.Api.GraphQL.Team;
using Team.Api.Mappers;
using Team.Api.Services;

namespace Team.Api.GraphQL.Member;

[MutationType]
[GraphQLDescription("Operations that manage teams, team membership, and invitations.")]
public class RootMutation(IGraphQlMapper graphQlMapper, ILogger<RootMutation> logger)
{
    [GraphQLDescription("Replaces the members associated with a team using the supplied patch fields.")]
    [UseResolverScope]
    public async Task<TeamPayload> UpdateTeamMembersAsync(
        [GraphQLDescription("Team identifier, member changes, and fields to update.")]
        UpdateTeamMembersInput input,
        [Service]
        ITeamMemberService teamMemberService,
        CancellationToken cancellationToken)
    {
        logger.LogInformation("Starting {OperationName} for Team {TeamId}", nameof(UpdateTeamMembersAsync), input.Id);

        try
        {
            var team = await teamMemberService.UpdateMembersAsync(input.Id, graphQlMapper.MapToTeamMembers(input), input.FieldsToUpdate,
                cancellationToken);
            logger.LogInformation("Completed {OperationName} for Team {TeamId}", nameof(UpdateTeamMembersAsync), input.Id);
            return new TeamPayload
            {
                ClientMutationId = input.ClientMutationId,
                Team = graphQlMapper.MapTo(team)!,
            };
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed {OperationName} for Team {TeamId}", nameof(UpdateTeamMembersAsync), input.Id);
            throw;
        }
    }

    [GraphQLDescription("Adds a customer as a member of a team.")]
    [UseResolverScope]
    public async Task<TeamMemberPayload> AddTeamMemberAsync(
        [GraphQLDescription("Team and customer details for the membership to create.")]
        AddTeamMemberInput input,
        [Service]
        ITeamMemberService teamMemberService,
        CancellationToken cancellationToken)
    {
        logger.LogInformation("Starting {OperationName} for Team {TeamId}", nameof(AddTeamMemberAsync), input.Id);

        try
        {
            var teamMember = await teamMemberService.AddAsync(input.Id, graphQlMapper.MapTo(input), cancellationToken);
            logger.LogInformation("Completed {OperationName} for Team {TeamId}", nameof(AddTeamMemberAsync), input.Id);
            return new TeamMemberPayload
            {
                ClientMutationId = input.ClientMutationId,
                TeamMember = graphQlMapper.MapTo(teamMember),
            };
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed {OperationName} for Team {TeamId}", nameof(AddTeamMemberAsync), input.Id);
            throw;
        }
    }

    [GraphQLDescription("Removes a member from a team.")]
    [UseResolverScope]
    public async Task<TeamMemberPayload> RemoveTeamMemberAsync(
        [GraphQLDescription("Identifier of the team membership to remove.")]
        RemoveTeamMemberInput input,
        [Service]
        ITeamMemberService teamMemberService,
        CancellationToken cancellationToken)
    {
        logger.LogInformation("Starting {OperationName} for TeamMember {TeamMemberId}", nameof(RemoveTeamMemberAsync), input.Id);

        try
        {
            var teamMember = await teamMemberService.RemoveAsync(input.Id, cancellationToken);
            logger.LogInformation("Completed {OperationName} for TeamMember {TeamMemberId}", nameof(RemoveTeamMemberAsync), input.Id);
            return new TeamMemberPayload
            {
                ClientMutationId = input.ClientMutationId,
                TeamMember = graphQlMapper.MapTo(teamMember),
            };
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed {OperationName} for TeamMember {TeamMemberId}", nameof(RemoveTeamMemberAsync), input.Id);
            throw;
        }
    }

    [GraphQLDescription("Changes the role assigned to a team member.")]
    [UseResolverScope]
    public async Task<TeamMemberDetailsPayload> ChangeTeamMemberRoleAsync(
        [GraphQLDescription("Membership identifier and the role to assign.")]
        ChangeTeamMemberRoleInput input,
        [Service]
        ITeamMemberService teamMemberService,
        CancellationToken cancellationToken)
    {
        logger.LogInformation("Starting {OperationName} for TeamMember {TeamMemberId}", nameof(ChangeTeamMemberRoleAsync), input.Id);

        try
        {
            var member = await teamMemberService.ChangeRoleAsync(input.Id, input.Role, cancellationToken);
            logger.LogInformation("Completed {OperationName} for TeamMember {TeamMemberId}", nameof(ChangeTeamMemberRoleAsync), input.Id);
            return new TeamMemberDetailsPayload
            {
                ClientMutationId = input.ClientMutationId,
                Member = graphQlMapper.MapTo(member),
            };
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed {OperationName} for TeamMember {TeamMemberId}", nameof(ChangeTeamMemberRoleAsync), input.Id);
            throw;
        }
    }

    [GraphQLDescription("Changes the status of the specified team memberships.")]
    [UseResolverScope]
    public async Task<TeamMembersDetailsPayload> ChangeTeamMembersStatusAsync(
        [GraphQLDescription("Membership identifiers and the status to apply.")]
        ChangeTeamMembersStatusInput input,
        [Service]
        ITeamMemberService organizationMemberService,
        CancellationToken cancellationToken)
    {
        logger.LogInformation("Starting {OperationName}", nameof(ChangeTeamMembersStatusAsync));

        try
        {
            var organizationMembers = await organizationMemberService.ChangeStatusAsync(
                [.. input.Ids.RemoveInvalidIds()],
                input.Status,
                cancellationToken);
            logger.LogInformation("Completed {OperationName}", nameof(ChangeTeamMembersStatusAsync));
            return new TeamMembersDetailsPayload
            {
                ClientMutationId = input.ClientMutationId,
                Members = [.. organizationMembers.Select(graphQlMapper.MapTo)],
            };
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed {OperationName}", nameof(ChangeTeamMembersStatusAsync));
            throw;
        }
    }

    [GraphQLDescription("Removes multiple members from a team.")]
    [UseResolverScope]
    public async Task<TeamMembersDetailsPayload> RemoveTeamMembersAsync(
        [GraphQLDescription("Team membership identifiers to remove.")]
        RemoveTeamMembersInput input,
        [Service]
        ITeamMemberService teamMemberService,
        CancellationToken cancellationToken)
    {
        logger.LogInformation("Starting {OperationName}", nameof(RemoveTeamMembersAsync));

        try
        {
            var organizationMembers = await teamMemberService.RemoveAsync([.. input.Ids.RemoveInvalidIds()], cancellationToken);
            logger.LogInformation("Completed {OperationName}", nameof(RemoveTeamMembersAsync));
            return new TeamMembersDetailsPayload
            {
                ClientMutationId = input.ClientMutationId,
                Members = [.. organizationMembers.Select(graphQlMapper.MapTo)],
            };
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed {OperationName}", nameof(RemoveTeamMembersAsync));
            throw;
        }
    }
}
