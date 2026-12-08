using Booking.Api.Mappers;
using Booking.Api.Services;
using Booking.Shared.Services.Cache;
using HotChocolate;
using HotChocolate.Types;

namespace Booking.Api.GraphQL.EntitlementPurchase;

[QueryType]
[GraphQLDescription("Queries for bookings, refunds, entitlements, subscriptions, payments, and resource availability.")]
public sealed class RootQuery
{
    [UseResolverScope]
    [GraphQLDescription("Returns entitlement purchase matching the supplied criteria.")]
    public async Task<EntitlementPurchaseDetails?> EntitlementPurchaseAsync(
        [GraphQLDescription("Identifier used to scope or select the purchase record.")]
        string purchaseId,
        [Service]
        ICachedCustomerService cachedCustomerService,
        [Service]
        IEntitlementPurchaseReadService entitlementPurchaseReadService,
        [Service]
        IEntitlementPurchaseGraphQlMapper graphQlMapper,
        CancellationToken cancellationToken)
    {
        var customerId = await cachedCustomerService.GetIdAsync(cancellationToken);
        var purchase = await entitlementPurchaseReadService.GetAuthorizedAsync(purchaseId, customerId, cancellationToken);
        return purchase is null ? null : graphQlMapper.Map(purchase);
    }

    [UseResolverScope]
    [GraphQLDescription("Returns entitlement purchases matching the supplied criteria.")]
    public async Task<IReadOnlyList<EntitlementPurchaseDetails>> EntitlementPurchasesAsync(
        [Service]
        ICachedCustomerService cachedCustomerService,
        [Service]
        IEntitlementPurchaseReadService entitlementPurchaseReadService,
        [Service]
        IEntitlementPurchaseGraphQlMapper graphQlMapper,
        CancellationToken cancellationToken)
    {
        var customerId = await cachedCustomerService.GetIdAsync(cancellationToken);
        var purchases = await entitlementPurchaseReadService.GetForCustomerAsync(customerId, cancellationToken);
        return [.. purchases.Select(graphQlMapper.Map)];
    }

    [UseResolverScope]
    [GraphQLDescription("Returns organization entitlement purchases matching the supplied criteria.")]
    public async Task<IReadOnlyList<EntitlementPurchaseDetails>> OrganizationEntitlementPurchasesAsync(
        [GraphQLDescription("Identifier of the organization used to scope the request.")]
        string organizationId,
        [Service]
        ICachedCustomerService cachedCustomerService,
        [Service]
        IEntitlementPurchaseReadService entitlementPurchaseReadService,
        [Service]
        IEntitlementPurchaseGraphQlMapper graphQlMapper,
        CancellationToken cancellationToken)
    {
        var customerId = await cachedCustomerService.GetIdAsync(cancellationToken);
        var purchases = await entitlementPurchaseReadService.GetForOrganizationAsync(organizationId, customerId, cancellationToken);
        return [.. purchases.Select(graphQlMapper.Map)];
    }
}
