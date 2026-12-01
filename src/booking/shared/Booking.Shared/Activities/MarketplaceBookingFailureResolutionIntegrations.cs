using Booking.Shared.Models;
using Booking.Shared.Services;
using Microsoft.Extensions.Logging;
using Temporalio.Activities;

namespace Booking.Shared.Activities;

public record ResolveExpiredMarketplaceBookingFailureInput(string FailureId);

public class MarketplaceBookingFailureResolutionIntegrations(
    IMarketplaceBookingFailureService failureService,
    ILogger<MarketplaceBookingFailureResolutionIntegrations> logger)
{
    [Activity]
    public async Task ResolveExpiredAsync(ResolveExpiredMarketplaceBookingFailureInput input)
    {
        var cancellationToken = ActivityExecutionContext.Current.CancellationToken;

        try
        {
            await failureService.ResolvePartialAsync(
                input.FailureId,
                MarketplaceBookingFailureResolutionDecisionConstants.Expired,
                null,
                cancellationToken);
        }
        catch (MarketplaceBookingFailureNotFoundException exception)
        {
            logger.LogInformation(exception,
                "Skipping expired marketplace booking failure resolution because the failure was removed. FailureId={FailureId}",
                input.FailureId);
        }
    }
}
