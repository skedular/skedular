using HotChocolate;

namespace Api.Shared.Services.Offering;

[GraphQLDescription("Entitlement reason code value and display label.")]
public enum EntitlementReasonCode
{
    [GraphQLDescription("Not set.")]
    NotSet = 0,

    [GraphQLDescription("Allowed.")]
    Allowed = 1,

    [GraphQLDescription("Free active user limit reached.")]
    FreeActiveUserLimitReached = 2,

    [GraphQLDescription("Free team limit reached.")]
    FreeTeamLimitReached = 3,

    [GraphQLDescription("Free location limit reached.")]
    FreeLocationLimitReached = 4,

    [GraphQLDescription("Enterprise capacity reached.")]
    EnterpriseCapacityReached = 5,

    [GraphQLDescription("Offering not found.")]
    OfferingNotFound = 6,

    [GraphQLDescription("Offering not effective.")]
    OfferingNotEffective = 7,

    [GraphQLDescription("Contact us required.")]
    ContactUsRequired = 8,

    [GraphQLDescription("Legacy offering unchanged.")]
    LegacyOfferingUnchanged = 9,

    [GraphQLDescription("Spaces booking quota reached.")]
    SpacesBookingQuotaReached = 10,

    [GraphQLDescription("Spaces offering state missing.")]
    SpacesOfferingStateMissing = 11,
}

public static class EntitlementReasonCodeExtensions
{
    extension(EntitlementReasonCode src)
    {
        public string ToEntitlementReasonCodeName() =>
            src switch
            {
                EntitlementReasonCode.NotSet => "Not Set",
                EntitlementReasonCode.Allowed => "Allowed",
                EntitlementReasonCode.FreeActiveUserLimitReached => "Free Active User Limit Reached",
                EntitlementReasonCode.FreeTeamLimitReached => "Free Team Limit Reached",
                EntitlementReasonCode.FreeLocationLimitReached => "Free Location Limit Reached",
                EntitlementReasonCode.EnterpriseCapacityReached => "Enterprise Capacity Reached",
                EntitlementReasonCode.OfferingNotFound => "Offering Not Found",
                EntitlementReasonCode.OfferingNotEffective => "Offering Not Effective",
                EntitlementReasonCode.ContactUsRequired => "Contact Us Required",
                EntitlementReasonCode.LegacyOfferingUnchanged => "Legacy Offering Unchanged",
                EntitlementReasonCode.SpacesBookingQuotaReached => "Spaces Booking Quota Reached",
                EntitlementReasonCode.SpacesOfferingStateMissing => "Spaces Offering State Missing",
                _ => throw new ArgumentOutOfRangeException(nameof(src), src,
                    $"Unexpected value for {nameof(src)}: {src}. Update enum mapping or caller input."),
            };
    }
}
