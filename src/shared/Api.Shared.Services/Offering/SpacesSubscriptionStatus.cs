using HotChocolate;

namespace Api.Shared.Services.Offering;

[GraphQLDescription("Values that describe spaces subscription in the Booking API.")]
public enum SpacesSubscriptionStatus
{
    [GraphQLDescription("Indicates that the item is not set.")]
    NotSet = 0,

    [GraphQLDescription("Trial active.")]
    TrialActive = 1,

    [GraphQLDescription("Indicates that the item is trial expiring.")]
    TrialExpiring = 2,

    [GraphQLDescription("Trial expired.")]
    TrialExpired = 3,

    [GraphQLDescription("Indicates that the item is complimentary bridge.")]
    ComplimentaryBridge = 4,

    [GraphQLDescription("Indicates that the item is paid active.")]
    PaidActive = 5,

    [GraphQLDescription("Indicates that the item is paid inactive.")]
    PaidInactive = 6,

    [GraphQLDescription("Indicates that the item is legacy active.")]
    LegacyActive = 7,

    [GraphQLDescription("Missing state.")]
    MissingState = 8,
}

public static class SpacesSubscriptionStatusExtensions
{
    extension(SpacesSubscriptionStatus status)
    {
        public string ToSpacesSubscriptionStatusName() =>
            status switch
            {
                SpacesSubscriptionStatus.NotSet => "Not Set",
                SpacesSubscriptionStatus.TrialActive => "Trial Active",
                SpacesSubscriptionStatus.TrialExpiring => "Trial Expiring",
                SpacesSubscriptionStatus.TrialExpired => "Trial Expired",
                SpacesSubscriptionStatus.ComplimentaryBridge => "Complimentary Bridge",
                SpacesSubscriptionStatus.PaidActive => "Paid Active",
                SpacesSubscriptionStatus.PaidInactive => "Paid Inactive",
                SpacesSubscriptionStatus.LegacyActive => "Legacy Active",
                SpacesSubscriptionStatus.MissingState => "Missing State",
                _ => throw new ArgumentOutOfRangeException(nameof(status), status,
                    $"Unexpected value for {nameof(status)}: {status}. Update enum mapping or caller input."),
            };
    }
}
