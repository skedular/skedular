namespace Booking.Shared.Services;

public sealed class MarketplaceBookingFailureNotFoundException(string failureId)
    : InvalidOperationException($"Marketplace booking failure was not found: {failureId}");
