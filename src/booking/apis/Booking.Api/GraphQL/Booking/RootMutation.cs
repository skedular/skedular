using Api.Shared.Services;
using Api.Shared.Services.Offering;
using Booking.Api.Mappers;
using Booking.Api.Models;
using Booking.Api.Services;
using Booking.Shared.Models;
using Booking.Shared.Services.Cache;
using HotChocolate;
using HotChocolate.Types;
using AdjustEntitlementInput = Booking.Api.GraphQL.Entitlement.AdjustEntitlementCreditInput;
using AdjustEntitlementPayload = Booking.Api.GraphQL.Entitlement.AdjustEntitlementCreditPayload;
using EntitlementAdjustmentService = Booking.Shared.Services.Entitlements.IEntitlementAdjustmentService;
using EntitlementBookingService = Booking.Shared.Services.Entitlements.IEntitlementBookingService;
using EntitlementInput = Booking.Api.GraphQL.Entitlement.ConsumeEntitlementCreditInput;
using EntitlementPayload = Booking.Api.GraphQL.Entitlement.ConsumeEntitlementCreditPayload;
using MarketplaceBookingAvailabilityConflict = Booking.Shared.Services.MarketplaceBookingAvailabilityConflict;
using MarketplaceBookingFailureService = Booking.Shared.Services.IMarketplaceBookingFailureService;
using SpacesSubscriptionStatus = Api.Shared.Services.Offering.SpacesSubscriptionStatus;

namespace Booking.Api.GraphQL.Booking;

[MutationType]
[GraphQLDescription("Operations that manage bookings, refunds, entitlements, subscriptions, and payment state.")]
public class RootMutation(IGraphQlMapper graphQlMapper)
{
    [UseResolverScope]
    [GraphQLDescription("Adjusts entitlement credit.")]
    public async Task<AdjustEntitlementPayload> AdjustEntitlementCreditAsync(
        [GraphQLDescription("Input values for this operation.")]
        AdjustEntitlementInput input,
        [Service]
        ICachedCustomerService cachedCustomerService,
        [Service]
        IEntitlementReadService entitlementReadService,
        [Service]
        EntitlementAdjustmentService adjustmentService,
        CancellationToken cancellationToken)
    {
        var actorCustomerId = await cachedCustomerService.GetIdAsync(cancellationToken);
        var entitlement = await entitlementReadService.GetAuthorizedForAdjustmentAsync(
            input.EntitlementId, actorCustomerId, cancellationToken);

        try
        {
            var entry = await adjustmentService.AdjustAsync(input.EntitlementId, input.Quantity, actorCustomerId, input.Reason,
                input.IdempotencyKey, cancellationToken);
            return new AdjustEntitlementPayload
            {
                ClientMutationId = input.ClientMutationId,
                LedgerEntry = graphQlMapper.MapTo(entry),
            };
        }
        catch (InvalidOperationException exception)
        {
            return new AdjustEntitlementPayload
            {
                ClientMutationId = input.ClientMutationId,
                Error = exception.Message,
            };
        }
    }

    [UseResolverScope]
    [GraphQLDescription("Consumes entitlement credit.")]
    public async Task<EntitlementPayload> ConsumeEntitlementCreditAsync(
        [GraphQLDescription("Input values for this operation.")]
        EntitlementInput input,
        [Service]
        ICachedCustomerService cachedCustomerService,
        [Service]
        EntitlementBookingService entitlementBookingService,
        CancellationToken cancellationToken)
    {
        try
        {
            var customerId = await cachedCustomerService.GetIdAsync(cancellationToken);
            var entry = await entitlementBookingService.ConsumeAsync(customerId, input.BookingId, input.IdempotencyKey, input.BookingAt,
                cancellationToken);
            return new EntitlementPayload
            {
                ClientMutationId = input.ClientMutationId,
                LedgerEntry = graphQlMapper.MapTo(entry),
            };
        }
        catch (InvalidOperationException exception)
        {
            return new EntitlementPayload
            {
                ClientMutationId = input.ClientMutationId,
                Error = exception.Message,
            };
        }
    }

    [UseResolverScope]
    [GraphQLDescription("Accepts partial marketplace booking.")]
    public async Task<MarketplaceBookingFailureDetails> AcceptPartialMarketplaceBookingAsync(
        [GraphQLDescription("Input values for this operation.")]
        ResolvePartialMarketplaceBookingInput input,
        [Service]
        MarketplaceBookingFailureService failureService,
        [Service]
        ICachedCustomerService cachedCustomerService,
        CancellationToken cancellationToken)
    {
        var customerId = await cachedCustomerService.GetIdAsync(cancellationToken);
        var result = await failureService.ResolvePartialAsync(
            input.Id,
            MarketplaceBookingFailureResolutionDecisionConstants.Accepted,
            customerId,
            cancellationToken);
        return graphQlMapper.MapTo(result);
    }

    [UseResolverScope]
    [GraphQLDescription("Declines partial marketplace booking.")]
    public async Task<MarketplaceBookingFailureDetails> DeclinePartialMarketplaceBookingAsync(
        [GraphQLDescription("Input values for this operation.")]
        ResolvePartialMarketplaceBookingInput input,
        [Service]
        MarketplaceBookingFailureService failureService,
        [Service]
        ICachedCustomerService cachedCustomerService,
        CancellationToken cancellationToken)
    {
        var customerId = await cachedCustomerService.GetIdAsync(cancellationToken);
        var result = await failureService.ResolvePartialAsync(
            input.Id,
            MarketplaceBookingFailureResolutionDecisionConstants.Declined,
            customerId,
            cancellationToken);
        return graphQlMapper.MapTo(result);
    }

    [UseResolverScope]
    [GraphQLDescription("Creates private booking.")]
    public async Task<BookingPayload> AddPrivateBookingAsync(
        [GraphQLDescription("Input values for this operation.")]
        AddPrivateBookingInput input,
        [Service]
        IPrivateBookingService privateBookingService,
        CancellationToken cancellationToken)
    {
        try
        {
            var booking = await privateBookingService.AddAsync(graphQlMapper.MapTo(input), input.FullOpeningHoursDate, cancellationToken);
            return new BookingPayload
            {
                ClientMutationId = input.ClientMutationId,
                Booking = graphQlMapper.MapTo(booking),
            };
        }
        catch (SpacesBookingQuotaExceeded exception)
        {
            return ToQuotaErrorPayload(input.ClientMutationId, exception);
        }
        catch (SpacesAccessDenied exception)
        {
            return ToAccessErrorPayload(input.ClientMutationId, exception);
        }
    }

    [UseResolverScope]
    [GraphQLDescription("Updates private booking.")]
    public async Task<BookingPayload> UpdatePrivateBookingAsync(
        [GraphQLDescription("Input values for this operation.")]
        UpdatePrivateBookingInput input,
        [Service]
        IPrivateBookingService privateBookingService,
        CancellationToken cancellationToken)
    {
        try
        {
            var booking = await privateBookingService.UpdateAsync(
                new PrivateBookingPatchRequest(graphQlMapper.MapTo(input), input.FieldsToUpdate),
                cancellationToken);
            return new BookingPayload
            {
                ClientMutationId = input.ClientMutationId,
                Booking = graphQlMapper.MapTo(booking),
            };
        }
        catch (SpacesAccessDenied exception)
        {
            return ToAccessErrorPayload(input.ClientMutationId, exception);
        }
    }

    [UseResolverScope]
    [GraphQLDescription("Deletes private booking.")]
    public async Task<BookingPayload> DeletePrivateBookingAsync(
        [GraphQLDescription("Input values for this operation.")]
        DeletePrivateBookingInput input,
        [Service]
        IPrivateBookingService privateBookingService,
        CancellationToken cancellationToken)
    {
        var booking = await privateBookingService.DeleteAsync(input.Id, cancellationToken);
        return new BookingPayload
        {
            ClientMutationId = input.ClientMutationId,
            Booking = graphQlMapper.MapTo(booking),
        };
    }

    [UseResolverScope]
    [GraphQLDescription("Creates marketplace booking.")]
    public async Task<BookingPayload> AddMarketplaceBookingAsync(
        [GraphQLDescription("Input values for this operation.")]
        AddMarketplaceBookingInput input,
        [Service]
        IMarketplaceBookingService marketplaceBookingService,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await marketplaceBookingService.AddAsync(graphQlMapper.MapTo(input), cancellationToken);
            if (result.Failure is not null)
            {
                return new BookingPayload
                {
                    ClientMutationId = input.ClientMutationId,
                    Failure = graphQlMapper.MapTo(result.Failure),
                };
            }

            return new BookingPayload
            {
                ClientMutationId = input.ClientMutationId,
                Booking = graphQlMapper.MapTo(result.Booking!),
            };
        }
        catch (SpacesBookingQuotaExceeded exception)
        {
            return ToQuotaErrorPayload(input.ClientMutationId, exception);
        }
        catch (SpacesAccessDenied exception)
        {
            return ToAccessErrorPayload(input.ClientMutationId, exception);
        }
        catch (MarketplaceBookingAvailabilityConflict exception)
        {
            return new BookingPayload
            {
                ClientMutationId = input.ClientMutationId,
                AvailabilityError = new BookingAvailabilityErrorDetails
                {
                    Message = exception.Message,
                    UnavailableResourceIds = exception.UnavailableResourceIds,
                },
            };
        }
    }

    [UseResolverScope]
    [GraphQLDescription("Creates marketplace credit bookings.")]
    public async Task<MarketplaceCreditBookingsPayload> AddMarketplaceCreditBookingsAsync(
        [GraphQLDescription("Input values for this operation.")]
        AddMarketplaceBookingInput input,
        [Service]
        IMarketplaceBookingService marketplaceBookingService,
        CancellationToken cancellationToken)
    {
        if (input.EntitlementId is null)
        {
            throw new InvalidOperationException("An entitlement is required for credit bookings.");
        }

        var bookings = await marketplaceBookingService.AddCreditBookingsAsync(
            graphQlMapper.MapTo(input), input.Quantity, cancellationToken);
        return new MarketplaceCreditBookingsPayload
        {
            ClientMutationId = input.ClientMutationId,
            Bookings = [.. bookings.Select(graphQlMapper.MapTo)],
        };
    }

    [UseResolverScope]
    [GraphQLDescription("Updates marketplace booking.")]
    public async Task<BookingPayload> UpdateMarketplaceBookingAsync(
        [GraphQLDescription("Input values for this operation.")]
        UpdateMarketplaceBookingInput input,
        [Service]
        IMarketplaceBookingService marketplaceBookingService,
        CancellationToken cancellationToken)
    {
        try
        {
            var booking = await marketplaceBookingService.UpdateAsync(
                new MarketplaceBookingPatchRequest(graphQlMapper.MapTo(input), input.FieldsToUpdate),
                cancellationToken);
            return new BookingPayload
            {
                ClientMutationId = input.ClientMutationId,
                Booking = graphQlMapper.MapTo(booking),
            };
        }
        catch (SpacesAccessDenied exception)
        {
            return ToAccessErrorPayload(input.ClientMutationId, exception);
        }
    }

    [UseResolverScope]
    [GraphQLDescription("Returns modify marketplace booking matching the supplied criteria.")]
    public async Task<ModifyMarketplaceBookingPayload> ModifyMarketplaceBookingAsync(
        [GraphQLDescription("Input values for this operation.")]
        ModifyMarketplaceBookingInput input,
        [Service]
        IMarketplaceBookingModificationService marketplaceBookingModificationService,
        CancellationToken cancellationToken)
    {
        try
        {
            if (input.ExpectedVersion < 0)
            {
                return new ModifyMarketplaceBookingPayload
                {
                    ClientMutationId = input.ClientMutationId,
                    EligibilityError = new MarketplaceBookingModificationEligibilityErrorDetails
                    {
                        Code = MarketplaceBookingModificationErrorCode.InvalidInput,
                        Message = "The booking version must be zero or greater.",
                    },
                };
            }

            var result = await marketplaceBookingModificationService.ModifyAsync(graphQlMapper.MapTo(input), cancellationToken);
            return ToModifyMarketplaceBookingPayload(input.ClientMutationId, result);
        }
        catch (SpacesAccessDenied exception)
        {
            return new ModifyMarketplaceBookingPayload
            {
                ClientMutationId = input.ClientMutationId,
                AccessError = new SpacesAccessErrorDetails
                {
                    ErrorCode = exception.ErrorCode,
                    Status = exception.Status,
                    ReasonCode = exception.ReasonCode,
                    UpgradeRequired = exception.UpgradeRequired,
                    Message = exception.Message,
                },
            };
        }
        catch (UnauthorizedAccessException exception)
        {
            return new ModifyMarketplaceBookingPayload
            {
                ClientMutationId = input.ClientMutationId,
                AccessError = new SpacesAccessErrorDetails
                {
                    ErrorCode = "INSUFFICIENT_MANAGEMENT_PERMISSION",
                    Status = SpacesSubscriptionStatus.MissingState,
                    ReasonCode = SpacesAccessReasonCode.ActionNotAllowed,
                    UpgradeRequired = false,
                    Message = exception.Message,
                },
            };
        }
    }

    [UseResolverScope]
    [GraphQLDescription("Deletes marketplace booking.")]
    public async Task<BookingPayload> DeleteMarketplaceBookingAsync(
        [GraphQLDescription("Input values for this operation.")]
        DeleteMarketplaceBookingInput input,
        [Service]
        IMarketplaceBookingService marketplaceBookingService,
        CancellationToken cancellationToken)
    {
        try
        {
            var booking = await marketplaceBookingService.DeleteAsync(input.Id, input.CancellationOverrideReason, cancellationToken);
            return new BookingPayload
            {
                ClientMutationId = input.ClientMutationId,
                Booking = graphQlMapper.MapTo(booking),
            };
        }
        catch (MarketplaceBookingCancellationNotAllowed exception)
        {
            return new BookingPayload
            {
                ClientMutationId = input.ClientMutationId,
                CancellationError = new CancellationErrorDetails
                {
                    Code = CancellationErrorCode.PolicyRestriction,
                    Message = exception.Message,
                },
            };
        }
        catch (MarketplaceBookingCancellationOverrideReasonRequired exception)
        {
            return new BookingPayload
            {
                ClientMutationId = input.ClientMutationId,
                CancellationError =
                    new CancellationErrorDetails
                    {
                        Code = CancellationErrorCode.OverrideReasonRequired,
                        Message = exception.Message,
                    },
            };
        }
        catch (UnauthorizedAccessException exception)
        {
            return new BookingPayload
            {
                ClientMutationId = input.ClientMutationId,
                CancellationError = new CancellationErrorDetails
                {
                    Code = CancellationErrorCode.InsufficientManagementPermission,
                    Message = exception.Message,
                },
            };
        }
    }

    private static BookingPayload ToQuotaErrorPayload(string? clientMutationId, SpacesBookingQuotaExceeded exception) =>
        new()
        {
            ClientMutationId = clientMutationId,
            QuotaError = new BookingSpacesQuotaErrorDetails
            {
                ErrorCode = exception.ErrorCode,
                ReasonCode =
                    new SpacesQuotaReasonCodeDetails
                    {
                        Type = exception.ReasonCode,
                        Name = exception.ReasonCode.ToSpacesQuotaReasonCodeName(),
                    },
                CurrentUsage = exception.CurrentUsage,
                QuotaLimit = exception.QuotaLimit,
                AttemptedCurrentPeriodCount = exception.AttemptedCurrentPeriodCount,
                ExcludedOutOfPeriodCount = exception.ExcludedOutOfPeriodCount,
                TotalAttemptedInstanceCount = exception.TotalAttemptedInstanceCount,
                RemainingQuota = exception.RemainingQuota,
                UpgradePlans =
                [
                    .. exception.UpgradePlans.Select(upgrade => new UpgradePlanDetails
                    {
                        PlanCode = upgrade.PlanCode,
                        Name = upgrade.Name,
                        Availability = upgrade.Availability,
                        PriceDescription = upgrade.PriceDescription,
                    }),
                ],
            },
        };

    private ModifyMarketplaceBookingPayload ToModifyMarketplaceBookingPayload(
        string? clientMutationId,
        MarketplaceBookingModificationResult result)
    {
        var payload = new ModifyMarketplaceBookingPayload
        {
            ClientMutationId = clientMutationId,
            Booking = result.Booking is null ? null : graphQlMapper.MapTo(result.Booking),
            Modification = result.Modification is null ? null : graphQlMapper.MapTo(result.Modification),
        };

        if (result.Error is null)
        {
            return payload;
        }

        switch (result.Error.Code)
        {
            case MarketplaceBookingModificationErrorCode.StaleVersion:
                payload.ConflictError = new MarketplaceBookingModificationConflictErrorDetails
                {
                    Code = result.Error.Code,
                    Message = result.Error.Message,
                    CurrentBooking = result.Error.CurrentBooking is null ? null : graphQlMapper.MapTo(result.Error.CurrentBooking),
                };
                break;
            case MarketplaceBookingModificationErrorCode.Unavailable:
                payload.AvailabilityError = new BookingAvailabilityErrorDetails
                {
                    Message = result.Error.Message,
                    UnavailableResourceIds = result.Error.UnavailableResourceIds ?? [],
                };
                break;
            default:
                payload.EligibilityError = new MarketplaceBookingModificationEligibilityErrorDetails
                {
                    Code = result.Error.Code,
                    Message = result.Error.Message,
                };
                break;
        }

        return payload;
    }

    private static BookingPayload ToAccessErrorPayload(string? clientMutationId, SpacesAccessDenied exception) =>
        new()
        {
            ClientMutationId = clientMutationId,
            AccessError = new SpacesAccessErrorDetails
            {
                ErrorCode = exception.ErrorCode,
                Status = exception.Status,
                ReasonCode = exception.ReasonCode,
                UpgradeRequired = exception.UpgradeRequired,
                Message = exception.Message,
            },
        };
}
