using HotChocolate;

namespace Api.Shared.Services.Offering;

[GraphQLDescription("Values that describe spaces access in the Booking API.")]
public enum SpacesAccessReasonCode
{
    [GraphQLDescription("Indicates not set as the reason for the access or quota decision.")]
    NotSet = 0,

    [GraphQLDescription("Indicates allowed trial as the reason for the access or quota decision.")]
    AllowedTrial = 1,

    [GraphQLDescription("Indicates allowed paid as the reason for the access or quota decision.")]
    AllowedPaid = 2,

    [GraphQLDescription("Indicates allowed complimentary bridge as the reason for the access or quota decision.")]
    AllowedComplimentaryBridge = 3,

    [GraphQLDescription("Indicates allowed protective action as the reason for the access or quota decision.")]
    AllowedProtectiveAction = 4,

    [GraphQLDescription("Indicates allowed read or recovery as the reason for the access or quota decision.")]
    AllowedReadOrRecovery = 5,

    [GraphQLDescription("Indicates trial expired as the reason for the access or quota decision.")]
    TrialExpired = 6,

    [GraphQLDescription("Indicates paid inactive as the reason for the access or quota decision.")]
    PaidInactive = 7,

    [GraphQLDescription("Indicates missing trial state as the reason for the access or quota decision.")]
    MissingTrialState = 8,

    [GraphQLDescription("Indicates missing offering state as the reason for the access or quota decision.")]
    MissingOfferingState = 9,

    [GraphQLDescription("Indicates action not allowed as the reason for the access or quota decision.")]
    ActionNotAllowed = 10,
}

public static class SpacesAccessReasonCodeExtensions
{
    extension(SpacesAccessReasonCode reasonCode)
    {
        public string ToSpacesAccessReasonCodeName() =>
            reasonCode switch
            {
                SpacesAccessReasonCode.NotSet => "Not Set",
                SpacesAccessReasonCode.AllowedTrial => "Allowed Trial",
                SpacesAccessReasonCode.AllowedPaid => "Allowed Paid",
                SpacesAccessReasonCode.AllowedComplimentaryBridge => "Allowed Complimentary Bridge",
                SpacesAccessReasonCode.AllowedProtectiveAction => "Allowed Protective Action",
                SpacesAccessReasonCode.AllowedReadOrRecovery => "Allowed Read or Recovery",
                SpacesAccessReasonCode.TrialExpired => "Trial Expired",
                SpacesAccessReasonCode.PaidInactive => "Paid Inactive",
                SpacesAccessReasonCode.MissingTrialState => "Missing Trial State",
                SpacesAccessReasonCode.MissingOfferingState => "Missing Offering State",
                SpacesAccessReasonCode.ActionNotAllowed => "Action Not Allowed",
                _ => throw new ArgumentOutOfRangeException(nameof(reasonCode), reasonCode,
                    $"Unexpected value for {nameof(reasonCode)}: {reasonCode}. Update enum mapping or caller input."),
            };
    }
}
