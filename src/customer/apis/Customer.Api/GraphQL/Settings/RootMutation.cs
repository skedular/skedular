using Customer.Api.GraphQL.Customer;
using Customer.Api.Mappers;
using Customer.Api.Services;
using HotChocolate;
using HotChocolate.Types;

namespace Customer.Api.GraphQL.Settings;

[MutationType]
public class RootMutation(IGraphQlMapper graphQlMapper)
{
    [GraphQLDescription("Marks organization onboarding as complete for the signed-in customer.")]
    [UseResolverScope]
    public async Task<CustomerPayload> CompleteOnboardingAsync(
        [GraphQLDescription("Client mutation metadata for marking organization onboarding complete.")]
        CompleteOrganizationOnboardingInput input,
        [Service]
        ICustomerSettingsService customerSettingsService,
        CancellationToken cancellationToken)
    {
        var customer = await customerSettingsService.CompleteOnboardingAsync(cancellationToken);
        return new CustomerPayload
        {
            ClientMutationId = input.ClientMutationId,
            Customer = graphQlMapper.MapTo(customer),
        };
    }

    [GraphQLDescription("Adds a location to the signed-in customer's preferred locations.")]
    [UseResolverScope]
    public async Task<CustomerPayload> AddCustomerPreferredLocationAsync(
        [GraphQLDescription("The location to add to the customer’s preferred locations.")]
        AddCustomerPreferredLocationInput input,
        [Service]
        ICustomerLocationSettingsService customerLocationSettingsService,
        CancellationToken cancellationToken)
    {
        var customer = await customerLocationSettingsService.AddCustomerPreferredLocationAsync(
            input.LocationId,
            null,
            false,
            cancellationToken);
        return new CustomerPayload
        {
            ClientMutationId = input.ClientMutationId,
            Customer = graphQlMapper.MapTo(customer),
        };
    }

    [GraphQLDescription("Removes a location from the signed-in customer's preferred locations.")]
    [UseResolverScope]
    public async Task<CustomerPayload> RemoveCustomerPreferredLocationAsync(
        [GraphQLDescription("The location to remove from the customer’s preferred locations.")]
        RemoveCustomerPreferredLocationInput input,
        [Service]
        ICustomerLocationSettingsService customerLocationSettingsService,
        CancellationToken cancellationToken)
    {
        var customer = await customerLocationSettingsService.RemoveCustomerPreferredLocationAsync(
            input.LocationId,
            null,
            cancellationToken);
        return new CustomerPayload
        {
            ClientMutationId = input.ClientMutationId,
            Customer = graphQlMapper.MapTo(customer),
        };
    }

    [GraphQLDescription("Sets the signed-in customer's default organization using an organization ID or custom domain.")]
    [UseResolverScope]
    public async Task<CustomerPayload> SetCustomerDefaultOrganizationAsync(
        [GraphQLDescription("The organization to set as the customer’s default.")]
        SetCustomerDefaultOrganizationInput input,
        [Service]
        ICustomerOrganizationSettingsService customerOrganizationSettingsService,
        CancellationToken cancellationToken)
    {
        var customer = await customerOrganizationSettingsService.SetCustomerDefaultOrganizationAsync(
            input.OrganizationId,
            input.OrganizationCustomDomain,
            null,
            false,
            cancellationToken);
        return new CustomerPayload
        {
            ClientMutationId = input.ClientMutationId,
            Customer = graphQlMapper.MapTo(customer),
        };
    }

    [GraphQLDescription("Clears the signed-in customer's default organization.")]
    [UseResolverScope]
    public async Task<CustomerPayload> ClearCustomerDefaultOrganizationAsync(
        [GraphQLDescription("Client mutation metadata for clearing the customer’s default organization.")]
        ClearCustomerDefaultOrganizationInput input,
        [Service]
        ICustomerOrganizationSettingsService customerOrganizationSettingsService,
        CancellationToken cancellationToken)
    {
        var customer = await customerOrganizationSettingsService.ClearCustomerDefaultOrganizationAsync(null, cancellationToken);
        return new CustomerPayload
        {
            ClientMutationId = input.ClientMutationId,
            Customer = graphQlMapper.MapTo(customer),
        };
    }

    [GraphQLDescription("Adds an organization tag to the signed-in customer's preferred tags.")]
    [UseResolverScope]
    public async Task<CustomerPayload> AddCustomerPreferredOrganizationTagAsync(
        [GraphQLDescription("The organization tag to add to the customer’s preferred tags.")]
        AddCustomerPreferredOrganizationTagInput input,
        [Service]
        ICustomerOrganizationTagSettingsService customerOrganizationTagSettingsService,
        CancellationToken cancellationToken)
    {
        var customer = await customerOrganizationTagSettingsService.AddCustomerPreferredOrganizationTagAsync(
            input.OrganizationTagId,
            null,
            cancellationToken);
        return new CustomerPayload
        {
            ClientMutationId = input.ClientMutationId,
            Customer = graphQlMapper.MapTo(customer),
        };
    }

    [GraphQLDescription("Removes an organization tag from the signed-in customer's preferred tags.")]
    [UseResolverScope]
    public async Task<CustomerPayload> RemoveCustomerPreferredOrganizationTagAsync(
        [GraphQLDescription("The organization tag to remove from the customer’s preferred tags.")]
        RemoveCustomerPreferredOrganizationTagInput input,
        [Service]
        ICustomerOrganizationTagSettingsService customerOrganizationTagSettingsService,
        CancellationToken cancellationToken)
    {
        var customer = await customerOrganizationTagSettingsService.RemoveCustomerPreferredOrganizationTagAsync(
            input.OrganizationTagId,
            null,
            cancellationToken);
        return new CustomerPayload
        {
            ClientMutationId = input.ClientMutationId,
            Customer = graphQlMapper.MapTo(customer),
        };
    }

    [GraphQLDescription("Adds a resource to the signed-in customer's preferred resources.")]
    [UseResolverScope]
    public async Task<CustomerPayload> AddCustomerPreferredResourceAsync(
        [GraphQLDescription("The resource to add to the customer’s preferred resources.")]
        AddCustomerPreferredResourceInput input,
        [Service]
        ICustomerResourceSettingsService customerResourceSettingsService,
        CancellationToken cancellationToken)
    {
        var customer = await customerResourceSettingsService.AddCustomerPreferredResourceAsync(input.ResourceId, null, cancellationToken);
        return new CustomerPayload
        {
            ClientMutationId = input.ClientMutationId,
            Customer = graphQlMapper.MapTo(customer),
        };
    }

    [GraphQLDescription("Removes a resource from the signed-in customer's preferred resources.")]
    [UseResolverScope]
    public async Task<CustomerPayload> RemoveCustomerPreferredResourceAsync(
        [GraphQLDescription("The resource to remove from the customer’s preferred resources.")]
        RemoveCustomerPreferredResourceInput input,
        [Service]
        ICustomerResourceSettingsService customerResourceSettingsService,
        CancellationToken cancellationToken)
    {
        var customer = await customerResourceSettingsService.RemoveCustomerPreferredResourceAsync(input.ResourceId, null, cancellationToken);
        return new CustomerPayload
        {
            ClientMutationId = input.ClientMutationId,
            Customer = graphQlMapper.MapTo(customer),
        };
    }

    [GraphQLDescription("Adds a location to the signed-in customer's favorite locations.")]
    [UseResolverScope]
    public async Task<CustomerPayload> AddCustomerFavouriteLocationAsync(
        [GraphQLDescription("The location to mark as a favorite for the customer.")]
        AddCustomerFavouriteLocationInput input,
        [Service]
        ICustomerLocationSettingsService customerLocationSettingsService,
        CancellationToken cancellationToken)
    {
        var customer = await customerLocationSettingsService.AddCustomerFavouriteLocationAsync(input.LocationId, cancellationToken);
        return new CustomerPayload
        {
            ClientMutationId = input.ClientMutationId,
            Customer = graphQlMapper.MapTo(customer),
        };
    }

    [GraphQLDescription("Removes a location from the signed-in customer's favorite locations.")]
    [UseResolverScope]
    public async Task<CustomerPayload> RemoveCustomerFavouriteLocationAsync(
        [GraphQLDescription("The location to remove from the customer’s favorites.")]
        RemoveCustomerFavouriteLocationInput input,
        [Service]
        ICustomerLocationSettingsService customerLocationSettingsService,
        CancellationToken cancellationToken)
    {
        var customer = await customerLocationSettingsService.RemoveCustomerFavouriteLocationAsync(input.LocationId, cancellationToken);
        return new CustomerPayload
        {
            ClientMutationId = input.ClientMutationId,
            Customer = graphQlMapper.MapTo(customer),
        };
    }
}
