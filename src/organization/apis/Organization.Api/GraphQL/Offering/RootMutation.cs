using Api.Shared.Services.Offering;
using HotChocolate;
using HotChocolate.Types;
using Organization.Api.Models;
using Organization.Api.Services;

namespace Organization.Api.GraphQL.Offering;

[MutationType]
[GraphQLDescription("Organization GraphQL mutation operations.")]
public class RootMutation
{
    [UseResolverScope]
    [GraphQLDescription("Updates organization offering and returns the updated result with any validation errors.")]
    public async Task<UpdateOrganizationOfferingPayload> UpdateOrganizationOfferingAsync(
        [GraphQLDescription("Input values for the updateOrganizationOffering operation.")]
        UpdateOrganizationOfferingInput input,
        [Service]
        IOrganizationOfferingService organizationOfferingService,
        CancellationToken cancellationToken)
    {
        await organizationOfferingService.UpdateOfferingPatchAsync(
            new OrganizationOfferingPatchRequest(
                input.OrganizationId,
                input.OrganizationCustomDomain,
                input.FieldsToUpdate,
                string.IsNullOrWhiteSpace(input.OfferingCode) ? null : input.OfferingCode.ToOfferingCode()),
            cancellationToken);
        return new UpdateOrganizationOfferingPayload
        {
            ClientMutationId = input.ClientMutationId,
        };
    }

    [UseResolverScope]
    [GraphQLDescription("Cancels organization offering and returns the updated result with any validation errors.")]
    public async Task<CancelOrganizationOfferingPayload> CancelOrganizationOfferingAsync(
        [GraphQLDescription("Input values for the cancelOrganizationOffering operation.")]
        CancelOrganizationOfferingInput input,
        [Service]
        IOrganizationOfferingService organizationOfferingService,
        CancellationToken cancellationToken)
    {
        await organizationOfferingService.CancelOfferingAsync(input.OrganizationId, input.OrganizationCustomDomain, cancellationToken);
        return new CancelOrganizationOfferingPayload
        {
            ClientMutationId = input.ClientMutationId,
        };
    }
}
