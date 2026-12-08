using Booking.Api.Mappers;
using Booking.Api.Services;
using Booking.Api.Services.Authorization;
using Booking.Shared.Services;
using Booking.Shared.Services.Cache;
using Enterprise.Shared.Context;
using HotChocolate;
using HotChocolate.Types;

namespace Booking.Api.GraphQL.Booking;

[MutationType]
[GraphQLDescription("Operations that review, cancel, retry, and reconcile Marketplace refunds.")]
public class MarketplaceRefundRootMutation(IGraphQlMapper graphQlMapper)
{
    [UseResolverScope]
    [GraphQLDescription("Approves marketplace refund.")]
    public async Task<MarketplaceRefundPayload> ApproveMarketplaceRefundAsync(
        [GraphQLDescription("Input values for the approveMarketplaceRefund operation.")]
        ApproveMarketplaceRefundInput input,
        [Service]
        IMarketplaceRefundAdminService marketplaceRefundAdminService,
        CancellationToken cancellationToken)
    {
        var refund = await marketplaceRefundAdminService.ApproveAsync(input.Id, cancellationToken);
        return new MarketplaceRefundPayload
        {
            ClientMutationId = input.ClientMutationId,
            MarketplaceRefund = graphQlMapper.MapTo(refund),
        };
    }

    [UseResolverScope]
    [GraphQLDescription("Rejects marketplace refund.")]
    public async Task<MarketplaceRefundPayload> RejectMarketplaceRefundAsync(
        [GraphQLDescription("Input values for the rejectMarketplaceRefund operation.")]
        RejectMarketplaceRefundInput input,
        [Service]
        IMarketplaceRefundAdminService marketplaceRefundAdminService,
        CancellationToken cancellationToken)
    {
        var refund = await marketplaceRefundAdminService.RejectAsync(input.Id, input.Reason, cancellationToken);
        return new MarketplaceRefundPayload
        {
            ClientMutationId = input.ClientMutationId,
            MarketplaceRefund = graphQlMapper.MapTo(refund),
        };
    }

    [UseResolverScope]
    [GraphQLDescription("Records bank transfer refund sent.")]
    public async Task<MarketplaceRefundPayload> RecordBankTransferRefundSentAsync(
        [GraphQLDescription("Input values for the recordBankTransferRefundSent operation.")]
        RecordBankTransferRefundSentInput input,
        [Service]
        IMarketplaceRefundAdminService service,
        CancellationToken cancellationToken)
    {
        var refund = await service.RecordBankTransferSentAsync(input.Id, input.BankTransferReference, cancellationToken);
        return new MarketplaceRefundPayload
        {
            ClientMutationId = input.ClientMutationId,
            MarketplaceRefund = graphQlMapper.MapTo(refund),
        };
    }

    [UseResolverScope]
    [GraphQLDescription("Confirms bank transfer refund received.")]
    public async Task<MarketplaceRefundPayload> ConfirmBankTransferRefundReceivedAsync(
        [GraphQLDescription("Input values for the confirmBankTransferRefundReceived operation.")]
        ConfirmBankTransferRefundReceivedInput input,
        [Service]
        IMarketplaceRefundAdminService service,
        CancellationToken cancellationToken)
    {
        var refund = await service.ConfirmBankTransferReceivedAsync(input.Id, cancellationToken);
        return new MarketplaceRefundPayload
        {
            ClientMutationId = input.ClientMutationId,
            MarketplaceRefund = graphQlMapper.MapTo(refund),
        };
    }

    [UseResolverScope]
    [GraphQLDescription("Retries marketplace refund.")]
    public async Task<MarketplaceRefundPayload> RetryMarketplaceRefundAsync(
        [GraphQLDescription("Input values for the retryMarketplaceRefund operation.")]
        RetryMarketplaceRefundInput input,
        [Service]
        IMarketplaceRefundAdminService service,
        CancellationToken cancellationToken)
    {
        var refund = await service.RetryAsync(input.Id, cancellationToken);
        return new MarketplaceRefundPayload
        {
            ClientMutationId = input.ClientMutationId,
            MarketplaceRefund = graphQlMapper.MapTo(refund),
        };
    }

    [UseResolverScope]
    [GraphQLDescription("Resolves refund reconciliation required.")]
    public async Task<MarketplaceRefundPayload> ResolveRefundReconciliationRequiredAsync(
        [GraphQLDescription("Input values for the resolveRefundReconciliationRequired operation.")]
        ResolveRefundReconciliationRequiredInput input,
        [Service]
        IMarketplaceRefundAdminService service,
        CancellationToken cancellationToken)
    {
        var refund = await service.ResolveReconciliationAsync(input.Id, input.Completed, input.Reason, input.ProviderReference, cancellationToken);
        return new MarketplaceRefundPayload
        {
            ClientMutationId = input.ClientMutationId,
            MarketplaceRefund = graphQlMapper.MapTo(refund),
        };
    }

    [UseResolverScope]
    [GraphQLDescription("Cancels marketplace refund.")]
    public async Task<MarketplaceRefundPayload> CancelMarketplaceRefundAsync(
        [GraphQLDescription("Input values for the cancelMarketplaceRefund operation.")]
        CancelMarketplaceRefundInput input,
        [Service]
        IMarketplaceRefundAdminService service,
        CancellationToken cancellationToken)
    {
        var refund = await service.CancelAsync(input.Id, input.Reason, cancellationToken);
        return new MarketplaceRefundPayload
        {
            ClientMutationId = input.ClientMutationId,
            MarketplaceRefund = graphQlMapper.MapTo(refund),
        };
    }

    [UseResolverScope]
    [GraphQLDescription("Creates partial marketplace refund.")]
    public async Task<MarketplaceRefundPayload> CreatePartialMarketplaceRefundAsync(
        [GraphQLDescription("Input values for the createPartialMarketplaceRefund operation.")]
        CreatePartialMarketplaceRefundInput input,
        [Service]
        IMarketplaceRefundAdminService service,
        CancellationToken cancellationToken)
    {
        var refund = await service.CreatePartialAsync(input.AllocationId, input.Amount, input.Reason, input.IdempotencyKey, cancellationToken);
        return new MarketplaceRefundPayload
        {
            ClientMutationId = input.ClientMutationId,
            MarketplaceRefund = graphQlMapper.MapTo(refund),
        };
    }

    [UseResolverScope]
    [GraphQLDescription("Resolves marketplace external refund reconciliation.")]
    public async Task<MarketplaceExternalRefundReconciliationPayload> ResolveMarketplaceExternalRefundReconciliationAsync(
        [GraphQLDescription("Input values for the resolveMarketplaceExternalRefundReconciliation operation.")]
        ResolveMarketplaceExternalRefundReconciliationInput input,
        [Service]
        IMarketplaceRefundOperationsService service,
        [Service]
        IOrganizationAuthorizationService organizationAuthorizationService,
        [Service]
        ICachedCustomerService cachedCustomerService,
        [Service]
        IContext context,
        CancellationToken cancellationToken)
    {
        var customerId = await cachedCustomerService.GetIdAsync(cancellationToken);
        if (!await organizationAuthorizationService.CanModifyPaymentMethodAsync(input.OrganizationId, customerId, cancellationToken))
        {
            throw new UnauthorizedAccessException();
        }

        var reconciliation = await service.ResolveExternalRefundAsync(
            input.Provider,
            input.ExternalRefundId,
            input.Status,
            input.Reason,
            input.OrganizationId,
            customerId,
            context.GetCorrelationId(),
            cancellationToken);
        return new MarketplaceExternalRefundReconciliationPayload
        {
            ClientMutationId = input.ClientMutationId,
            Reconciliation = new MarketplaceExternalRefundReconciliationDetails
            {
                Id = reconciliation.Id,
                Provider = reconciliation.Provider.ToString(),
                ExternalRefundId = reconciliation.ExternalRefundId,
                Amount = reconciliation.Amount,
                Currency = reconciliation.Currency?.ToString().ToLowerInvariant(),
                Status = reconciliation.Status.ToString(),
                FirstSeenAt = reconciliation.FirstSeenAt,
                LastSeenAt = reconciliation.LastSeenAt,
                ResolutionReason = reconciliation.ResolutionReason,
                ResolutionActorCustomerId = reconciliation.ResolutionActorCustomerId,
                ResolutionCorrelationId = reconciliation.ResolutionCorrelationId,
            },
        };
    }

    [UseResolverScope]
    [GraphQLDescription("Resolves unassigned marketplace external refund reconciliation.")]
    public async Task<MarketplaceExternalRefundReconciliationPayload> ResolveUnassignedMarketplaceExternalRefundReconciliationAsync(
        [GraphQLDescription("Input values for the resolveUnassignedMarketplaceExternalRefundReconciliation operation.")]
        ResolveUnassignedMarketplaceExternalRefundReconciliationInput input,
        [Service]
        IMarketplaceRefundOperationsService service,
        [Service]
        IPlatformOperationsAuthorizationService authorizationService,
        [Service]
        ICachedCustomerService cachedCustomerService,
        [Service]
        IContext context,
        CancellationToken cancellationToken)
    {
        if (!authorizationService.IsAuthorized())
        {
            throw new UnauthorizedAccessException();
        }

        var reconciliation = await service.ResolveUnassignedExternalRefundAsync(
            input.Provider,
            input.ExternalRefundId,
            input.Status,
            input.Reason,
            await cachedCustomerService.GetIdAsync(cancellationToken),
            context.GetCorrelationId(),
            cancellationToken);
        return new MarketplaceExternalRefundReconciliationPayload
        {
            ClientMutationId = input.ClientMutationId,
            Reconciliation = new MarketplaceExternalRefundReconciliationDetails
            {
                Id = reconciliation.Id,
                Provider = reconciliation.Provider.ToString(),
                ExternalRefundId = reconciliation.ExternalRefundId,
                Amount = reconciliation.Amount,
                Currency = reconciliation.Currency?.ToString().ToLowerInvariant(),
                Status = reconciliation.Status.ToString(),
                FirstSeenAt = reconciliation.FirstSeenAt,
                LastSeenAt = reconciliation.LastSeenAt,
                ResolutionReason = reconciliation.ResolutionReason,
                ResolutionActorCustomerId = reconciliation.ResolutionActorCustomerId,
                ResolutionCorrelationId = reconciliation.ResolutionCorrelationId,
            },
        };
    }
}
