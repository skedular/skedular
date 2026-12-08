using HotChocolate;

namespace Api.Shared.Services.Offering;

[GraphQLDescription("Values that describe spaces quota in the Booking API.")]
public enum SpacesQuotaReasonCode
{
    [GraphQLDescription("Indicates not set as the reason for the access or quota decision.")]
    NotSet = 0,

    [GraphQLDescription("Indicates within quota as the reason for the access or quota decision.")]
    WithinQuota = 1,

    [GraphQLDescription("Indicates free tier limit exceeded as the reason for the access or quota decision.")]
    FreeTierLimitExceeded = 2,

    [GraphQLDescription("Indicates paid tier limit exceeded as the reason for the access or quota decision.")]
    PaidTierLimitExceeded = 3,

    [GraphQLDescription("Indicates custom capacity exceeded as the reason for the access or quota decision.")]
    CustomCapacityExceeded = 4,

    [GraphQLDescription("Indicates missing offering state as the reason for the access or quota decision.")]
    MissingOfferingState = 5,

    [GraphQLDescription("Indicates out of period excluded as the reason for the access or quota decision.")]
    OutOfPeriodExcluded = 6,

    [GraphQLDescription("Indicates trial expired as the reason for the access or quota decision.")]
    TrialExpired = 7,
}

public static class SpacesQuotaReasonCodeExtensions
{
    extension(SpacesQuotaReasonCode src)
    {
        public string ToSpacesQuotaReasonCodeName() =>
            src switch
            {
                SpacesQuotaReasonCode.NotSet => "Not Set",
                SpacesQuotaReasonCode.WithinQuota => "Within Quota",
                SpacesQuotaReasonCode.FreeTierLimitExceeded => "Free Tier Limit Exceeded",
                SpacesQuotaReasonCode.PaidTierLimitExceeded => "Paid Tier Limit Exceeded",
                SpacesQuotaReasonCode.CustomCapacityExceeded => "Custom Capacity Exceeded",
                SpacesQuotaReasonCode.MissingOfferingState => "Missing Offering State",
                SpacesQuotaReasonCode.OutOfPeriodExcluded => "Out Of Period Excluded",
                SpacesQuotaReasonCode.TrialExpired => "Trial Expired",
                _ => throw new ArgumentOutOfRangeException(nameof(src), src,
                    $"Unexpected value for {nameof(src)}: {src}. Update enum mapping or caller input."),
            };
    }
}
