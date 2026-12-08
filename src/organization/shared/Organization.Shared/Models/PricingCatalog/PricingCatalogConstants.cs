using HotChocolate;

namespace Organization.Shared.Models.PricingCatalog;

[GraphQLDescription("Pricing catalog product offering code value and display label.")]
public enum PricingCatalogProductOfferingCode
{
    [GraphQLDescription("Not set.")]
    NotSet = 0,

    [GraphQLDescription("Teams.")]
    Teams = 1,

    [GraphQLDescription("Spaces.")]
    Spaces = 2,

    [GraphQLDescription("Host.")]
    Host = 3,
}

[GraphQLDescription("Pricing catalog version status value and display label.")]
public enum PricingCatalogVersionStatus
{
    [GraphQLDescription("Active.")]
    Active = 0,
}

[GraphQLDescription("Detailed information about pricing catalog visibility.")]
public enum PricingCatalogVisibility
{
    [GraphQLDescription("Public.")]
    Public = 0,
}

[GraphQLDescription("Pricing catalog subscription plan code value and display label.")]
public enum PricingCatalogSubscriptionPlanCode
{
    [GraphQLDescription("Not set.")]
    NotSet = 0,

    [GraphQLDescription("Free.")]
    Free = 1,

    [GraphQLDescription("Pay as you go.")]
    PayAsYouGo = 2,

    [GraphQLDescription("Enterprise capacity.")]
    EnterpriseCapacity = 3,

    [GraphQLDescription("Legacy early bird.")]
    LegacyEarlyBird = 4,

    [GraphQLDescription("Growth.")]
    Growth = 5,

    [GraphQLDescription("Business.")]
    Business = 6,

    [GraphQLDescription("Contact us.")]
    ContactUs = 7,
}

[GraphQLDescription("Pricing catalog commercial model value and display label.")]
public enum PricingCatalogCommercialModel
{
    [GraphQLDescription("Free.")]
    Free = 0,

    [GraphQLDescription("Usage based.")]
    UsageBased = 1,

    [GraphQLDescription("Capacity based.")]
    CapacityBased = 2,
}

[GraphQLDescription("Detailed information about pricing catalog plan availability.")]
public enum PricingCatalogPlanAvailability
{
    [GraphQLDescription("Not set.")]
    NotSet = 0,

    [GraphQLDescription("Self service.")]
    SelfService = 1,

    [GraphQLDescription("Contact us.")]
    ContactUs = 2,

    [GraphQLDescription("Hidden.")]
    Hidden = 3,

    [GraphQLDescription("Deprecated.")]
    Deprecated = 4,

    [GraphQLDescription("Unavailable.")]
    Unavailable = 5,

    [GraphQLDescription("Existing customers only.")]
    ExistingCustomersOnly = 6,
}

[GraphQLDescription("Organization offering plan status value and display label.")]
public enum OrganizationOfferingPlanStatus
{
    [GraphQLDescription("Not set.")]
    NotSet = 0,

    [GraphQLDescription("Pending.")]
    Pending = 1,

    [GraphQLDescription("Active.")]
    Active = 2,

    [GraphQLDescription("Scheduled change.")]
    ScheduledChange = 3,

    [GraphQLDescription("Canceled.")]
    Canceled = 4,

    [GraphQLDescription("Expired.")]
    Expired = 5,

    [GraphQLDescription("Legacy.")]
    Legacy = 6,
}

public static class PricingCatalogConstants
{
    public const string CurrentTeamsCatalogVersion = CatalogVersionConstants.TeamsV1;
    public const string CurrentSpacesCatalogVersion = CatalogVersionConstants.SpacesV1;
    public const string CurrentHostCatalogVersion = CatalogVersionConstants.HostV1;
}

public static class PricingCatalogNameExtensions
{
    extension(PricingCatalogProductOfferingCode code)
    {
        public string ToPricingCatalogProductOfferingCodeName() =>
            code switch
            {
                PricingCatalogProductOfferingCode.Teams => "Teams",
                PricingCatalogProductOfferingCode.Spaces => "Spaces",
                PricingCatalogProductOfferingCode.Host => "Host",
                PricingCatalogProductOfferingCode.NotSet => "Not set",
                _ => throw new ArgumentOutOfRangeException(nameof(code), code,
                    $"Unexpected value for {nameof(code)}: {code}. Update enum mapping or caller input."),
            };
    }

    extension(PricingCatalogSubscriptionPlanCode code)
    {
        public string ToPricingCatalogSubscriptionPlanCodeName() =>
            code switch
            {
                PricingCatalogSubscriptionPlanCode.Free => "Free",
                PricingCatalogSubscriptionPlanCode.PayAsYouGo => "Pay As You Go",
                PricingCatalogSubscriptionPlanCode.EnterpriseCapacity => "Enterprise Capacity",
                PricingCatalogSubscriptionPlanCode.LegacyEarlyBird => "Early Bird",
                PricingCatalogSubscriptionPlanCode.Growth => "Growth",
                PricingCatalogSubscriptionPlanCode.Business => "Business",
                PricingCatalogSubscriptionPlanCode.ContactUs => "Contact Us",
                PricingCatalogSubscriptionPlanCode.NotSet => "Not set",
                _ => throw new ArgumentOutOfRangeException(nameof(code), code,
                    $"Unexpected value for {nameof(code)}: {code}. Update enum mapping or caller input."),
            };
    }

    extension(PricingCatalogPlanAvailability availability)
    {
        public string ToPricingCatalogPlanAvailabilityName() =>
            availability switch
            {
                PricingCatalogPlanAvailability.SelfService => "Self-service",
                PricingCatalogPlanAvailability.ContactUs => "Contact Us",
                PricingCatalogPlanAvailability.Hidden => "Hidden",
                PricingCatalogPlanAvailability.Deprecated => "Deprecated",
                PricingCatalogPlanAvailability.Unavailable => "Unavailable",
                PricingCatalogPlanAvailability.ExistingCustomersOnly => "Existing customers only",
                PricingCatalogPlanAvailability.NotSet => "Not set",
                _ => throw new ArgumentOutOfRangeException(nameof(availability), availability,
                    $"Unexpected value for {nameof(availability)}: {availability}. Update enum mapping or caller input."),
            };
    }

    extension(OrganizationOfferingPlanStatus status)
    {
        public string ToOrganizationOfferingPlanStatusName() =>
            status switch
            {
                OrganizationOfferingPlanStatus.Pending => "Pending",
                OrganizationOfferingPlanStatus.Active => "Active",
                OrganizationOfferingPlanStatus.ScheduledChange => "Scheduled change",
                OrganizationOfferingPlanStatus.Canceled => "Canceled",
                OrganizationOfferingPlanStatus.Expired => "Expired",
                OrganizationOfferingPlanStatus.Legacy => "Legacy",
                OrganizationOfferingPlanStatus.NotSet => "Not set",
                _ => throw new ArgumentOutOfRangeException(nameof(status), status,
                    $"Unexpected value for {nameof(status)}: {status}. Update enum mapping or caller input."),
            };
    }
}
