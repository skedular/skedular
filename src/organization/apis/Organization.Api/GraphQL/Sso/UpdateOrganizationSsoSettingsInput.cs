using HotChocolate;
using Organization.Api.Models;

// ReSharper disable ClassNeverInstantiated.Global

namespace Organization.Api.GraphQL.Sso;

[GraphQLName("UpdateOrganizationSsoSettingsInput")]
[GraphQLDescription("Input values for update organization sso settings operations.")]
public class UpdateOrganizationSsoSettingsInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Identifier of the organization to which the request applies.")]
    [GraphQLName("organizationId")]
    public string? OrganizationId { get; set; }


    [GraphQLDescription("Organization custom domain used to scope the request.")]
    [GraphQLName("organizationCustomDomain")]
    public string? OrganizationCustomDomain { get; set; }


    [GraphQLDescription("Fields to update; omitted fields retain their current values.")]
    [GraphQLName("fieldsToUpdate")]
    public IEnumerable<OrganizationSsoSettingsPatchField> FieldsToUpdate { get; set; } = [];


    [GraphQLDescription("Entity id value to set on the update organization sso settings request.")]
    [GraphQLName("entityId")]
    public string EntityId { get; set; } = string.Empty;


    [GraphQLDescription("Login url value to set on the update organization sso settings request.")]
    [GraphQLName("loginUrl")]
    public string LoginUrl { get; set; } = string.Empty;


    [GraphQLDescription("App federation metadata url value to set on the update organization sso settings request.")]
    [GraphQLName("appFederationMetadataUrl")]
    public string AppFederationMetadataUrl { get; set; } = string.Empty;


    [GraphQLDescription("Is active value to set on the update organization sso settings request.")]
    [GraphQLName("isActive")]
    public bool IsActive { get; set; } = true;
}
