using Booking.Api.Mappers;
using Booking.Api.Services;
using Booking.Shared.Services.Cache;
using Booking.Shared.Services.Entitlements;
using HotChocolate;
using HotChocolate.Types;

namespace Booking.Api.GraphQL.Entitlement;

[QueryType]
[GraphQLDescription("Queries for bookings, refunds, entitlements, subscriptions, payments, and resource availability.")]
public sealed class RootQuery(IGraphQlMapper graphQlMapper)
{
    [UseResolverScope]
    [GraphQLDescription("Returns my entitlements matching the supplied criteria.")]
    public async Task<IReadOnlyList<EntitlementDetails>> MyEntitlementsAsync(
        [Service]
        ICachedCustomerService cachedCustomerService,
        [Service]
        IEntitlementService entitlementService,
        CancellationToken cancellationToken)
    {
        var customerId = await cachedCustomerService.GetIdAsync(cancellationToken);
        var entitlements = await entitlementService.GetForCustomerAsync(customerId, cancellationToken);
        return [.. entitlements.Select(graphQlMapper.MapTo)];
    }

    [UseResolverScope]
    [GraphQLDescription("Returns entitlement matching the supplied criteria.")]
    public async Task<EntitlementDetails?> EntitlementAsync(
        [GraphQLDescription("Identifier of the item to retrieve or modify.")]
        string id,
        [Service]
        IEntitlementReadService entitlementReadService,
        [Service]
        ICachedCustomerService cachedCustomerService,
        CancellationToken cancellationToken) =>
        await entitlementReadService.GetAuthorizedAsync(id, await cachedCustomerService.GetIdAsync(cancellationToken), cancellationToken) is
            { } entitlement
            ? graphQlMapper.MapTo(entitlement)
            : null;

    [UseResolverScope]
    [GraphQLDescription("Returns entitlements by customer matching the supplied criteria.")]
    public async Task<IReadOnlyList<EntitlementDetails>> EntitlementsByCustomerAsync(
        [GraphQLDescription("Identifier of the customer used to scope the request.")]
        string customerId,
        [Service]
        IEntitlementReadService entitlementReadService,
        [Service]
        ICachedCustomerService cachedCustomerService,
        CancellationToken cancellationToken)
    {
        var entitlements = await entitlementReadService.GetForCustomerAsync(customerId,
            await cachedCustomerService.GetIdAsync(cancellationToken), cancellationToken);
        return [.. entitlements.Select(graphQlMapper.MapTo)];
    }

    [UseResolverScope]
    [GraphQLDescription("Returns organization entitlements matching the supplied criteria.")]
    public async Task<IReadOnlyList<EntitlementDetails>> OrganizationEntitlementsAsync(
        [GraphQLDescription("Identifier of the organization used to scope the request.")]
        string organizationId,
        [Service]
        IEntitlementReadService entitlementReadService,
        [Service]
        ICachedCustomerService cachedCustomerService,
        CancellationToken cancellationToken)
    {
        var customerId = await cachedCustomerService.GetIdAsync(cancellationToken);
        var entitlements = await entitlementReadService.GetForOrganizationAsync(organizationId, customerId, cancellationToken);
        return [.. entitlements.Select(graphQlMapper.MapTo)];
    }
}
