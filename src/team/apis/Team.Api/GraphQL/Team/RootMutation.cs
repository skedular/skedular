using HotChocolate;
using HotChocolate.Types;
using Team.Api.Mappers;
using Team.Api.Models;
using Team.Api.Services;

namespace Team.Api.GraphQL.Team;

[MutationType]
[GraphQLDescription("Operations that manage teams, team membership, and invitations.")]
public class RootMutation(IGraphQlMapper graphQlMapper, ILogger<RootMutation> logger)
{
    [GraphQLDescription("Creates a team and returns the created team in the mutation payload.")]
    [UseResolverScope]
    public async Task<TeamPayload> AddTeamAsync(
        [GraphQLDescription("Team details and member data used to create the team.")]
        AddTeamInput input,
        [Service]
        ITeamService teamService,
        CancellationToken cancellationToken)
    {
        logger.LogInformation("Starting {OperationName}", nameof(AddTeamAsync));
        var team = await teamService.AddAsync(graphQlMapper.MapTo(input), cancellationToken);
        logger.LogInformation("Completed {OperationName}", nameof(AddTeamAsync));
        return new TeamPayload
        {
            ClientMutationId = input.ClientMutationId,
            Team = graphQlMapper.MapTo(team)!,
        };
    }

    [GraphQLDescription("Updates the supplied team fields and returns the updated team.")]
    [UseResolverScope]
    public async Task<TeamPayload> UpdateTeamAsync(
        [GraphQLDescription("Team identifier, patch values, and fields to update.")]
        UpdateTeamInput input,
        [Service]
        ITeamService teamService,
        CancellationToken cancellationToken)
    {
        var team = await teamService.UpdateAsync(new TeamPatchRequest(graphQlMapper.MapTo(input), input.FieldsToUpdate), cancellationToken);
        return new TeamPayload
        {
            ClientMutationId = input.ClientMutationId,
            Team = graphQlMapper.MapTo(team)!,
        };
    }

    [GraphQLDescription("Deletes the specified team and returns its final team representation.")]
    [UseResolverScope]
    public async Task<TeamPayload> DeleteTeamAsync(
        [GraphQLDescription("Identifier of the team to delete.")]
        DeleteTeamInput input,
        [Service]
        ITeamService teamService,
        CancellationToken cancellationToken)
    {
        var team = await teamService.DeleteAsync(input.Id, cancellationToken);
        return new TeamPayload
        {
            ClientMutationId = input.ClientMutationId,
            Team = graphQlMapper.MapTo(team)!,
        };
    }

    [GraphQLDescription("Updates a team and its members together, returning the updated team.")]
    [UseResolverScope]
    public async Task<TeamPayload> UpdateTeamAndTeamMembersAsync(
        [GraphQLDescription("Team changes and member changes to apply together.")]
        UpdateTeamAndTeamMembersInput input,
        [Service]
        ITeamService teamService,
        CancellationToken cancellationToken)
    {
        var team = await teamService.UpdateAsync(
            new TeamAndMembersPatchRequest(graphQlMapper.MapTo(input), input.FieldsToUpdate),
            cancellationToken);
        return new TeamPayload
        {
            ClientMutationId = input.ClientMutationId,
            Team = graphQlMapper.MapTo(team)!,
        };
    }
}
