using Api.Shared.Clients.Events.Skedular.Team.V1;
using Api.Shared.Services.Models;
using Api.Shared.Services.Offering;
using Booking.Shared.Models;
using Enterprise.Shared;
using Currency = Api.Shared.Clients.Events.Skedular.Marketplace.V1.Currency;
using Customer = Booking.Shared.Database.Entities.Customer;
using CustomerType = Api.Shared.Clients.Events.Skedular.Customer.V1.CustomerType;
using Event = Api.Shared.Clients.Events.Skedular.Customer.V1.Event;
using Identity = Booking.Shared.Database.Entities.Identity;
using IdentityKind = Api.Shared.Clients.Events.Skedular.Customer.V1.IdentityKind;
using ListingMetadata = Api.Shared.Services.Models.ListingMetadata;
using Location = Booking.Shared.Models.Location;
using LocationType = Api.Shared.Clients.Events.Skedular.Location.V1.LocationType;
using Offering = Api.Shared.Services.Models.Offering;
using Organization = Booking.Shared.Models.Organization;
using OrganizationBillingCycle = Api.Shared.Clients.Events.Skedular.Organization.V1.OrganizationBillingCycle;
using OrganizationMember = Booking.Shared.Database.Entities.OrganizationMember;
using OrganizationMemberRole = Api.Shared.Clients.Events.Skedular.Organization.V1.OrganizationMemberRole;
using OrganizationMemberStatus = Api.Shared.Clients.Events.Skedular.Organization.V1.OrganizationMemberStatus;
using OrganizationSsoSetting = Booking.Shared.Models.OrganizationSsoSetting;
using OrganizationTag = Booking.Shared.Database.Entities.OrganizationTag;
using OrganizationType = Api.Shared.Clients.Events.Skedular.Organization.V1.OrganizationType;
using PaymentMethod = Api.Shared.Clients.Events.Skedular.Marketplace.V1.PaymentMethod;
using Product = Booking.Shared.Models.Product;
using ProductPricing = Api.Shared.Clients.Events.Skedular.Marketplace.V1.ProductPricing;
using ProductPricingBillingMode = Api.Shared.Clients.Events.Skedular.Marketplace.V1.ProductPricingBillingMode;
using ProductPricingFulfillmentType = Api.Shared.Clients.Events.Skedular.Marketplace.V1.ProductPricingFulfillmentType;
using ProductType = Api.Shared.Clients.Events.Skedular.Marketplace.V1.ProductType;
using ProductVersion = Booking.Shared.Models.ProductVersion;
using Resource = Booking.Shared.Database.Entities.Resource;
using Team = Booking.Shared.Models.Team;
using TeamMember = Booking.Shared.Database.Entities.TeamMember;


namespace Booking.Processors.Mappers;

public interface IEventMapper
{
    Shared.Models.Customer MapTo(Event src);
    Organization MapTo(Api.Shared.Clients.Events.Skedular.Organization.V1.Event src);
    Location MapTo(Api.Shared.Clients.Events.Skedular.Location.V1.Event src);
    Team MapTo(Api.Shared.Clients.Events.Skedular.Team.V1.Event src);
    Shared.Database.Entities.Organization MergeToEntity(Organization src, Shared.Database.Entities.Organization dest);
    Product MapTo(Api.Shared.Clients.Events.Skedular.Marketplace.V1.Event src);

    Shared.Database.Entities.Product MergeToEntity(
        Product src,
        Shared.Database.Entities.Product dest,
        Shared.Database.Entities.Organization organization,
        IEnumerable<Shared.Database.Entities.ProductVersion> productVersions);

    Shared.Database.Entities.ProductVersion MergeToEntity(
        ProductVersion src,
        Shared.Database.Entities.ProductVersion dest,
        Shared.Database.Entities.Product product,
        IEnumerable<OrganizationTag> organizationTags);

    Shared.Database.Entities.Location MergeToEntity(
        Location src,
        Shared.Database.Entities.Location dest,
        Shared.Database.Entities.Organization organization,
        IEnumerable<OrganizationTag> organizationTags);

    Shared.Database.Entities.Team MergeToEntity(Team src, Shared.Database.Entities.Team dest, Shared.Database.Entities.Organization organization);
    OrganizationMember MapToEntity(Shared.Models.OrganizationMember src, Shared.Database.Entities.Organization organization, Customer customer);

    OrganizationMember MergeToEntity(
        Shared.Models.OrganizationMember src,
        OrganizationMember dest,
        Shared.Database.Entities.Organization organization,
        Customer customer);

    TeamMember MapToEntity(Shared.Models.TeamMember src, Shared.Database.Entities.Team organization, Customer customer);
    TeamMember MergeToEntity(Shared.Models.TeamMember src, TeamMember dest, Shared.Database.Entities.Team team, Customer customer);
    Resource MapToEntity(Shared.Models.Resource src, Shared.Database.Entities.Location location, IEnumerable<OrganizationTag> organizationTags);

    Resource MergeToEntity(
        Shared.Models.Resource src,
        Resource dest,
        Shared.Database.Entities.Location? location,
        IEnumerable<OrganizationTag> organizationTags);

    Customer MergeToEntity(
        Shared.Models.Customer src,
        Customer dest,
        IEnumerable<Identity> identities,
        Shared.Database.Entities.Organization? defaultOrganization,
        IReadOnlyList<Shared.Database.Entities.Location> preferredLocations,
        IReadOnlyList<Resource> preferredResources,
        IEnumerable<OrganizationTag> preferredOrganizationTags);

    Identity MapToEntity(Shared.Models.Identity src, Customer? customer);
    Identity MergeToEntity(Shared.Models.Identity src, Identity dest, Customer? customer);
    OrganizationTag MapToEntity(Shared.Models.OrganizationTag src, Shared.Database.Entities.Organization organization);
    OrganizationTag MergeToEntity(Shared.Models.OrganizationTag src, OrganizationTag dest, Shared.Database.Entities.Organization organization);
    Shared.Database.Entities.OrganizationSsoSetting MapTo(OrganizationSsoSetting src, Shared.Database.Entities.Organization organization);

    Shared.Database.Entities.OrganizationSsoSetting MergeTo(
        OrganizationSsoSetting src,
        Shared.Database.Entities.OrganizationSsoSetting dest,
        Shared.Database.Entities.Organization organization);
}

public class EventMapper : IEventMapper
{
    public Shared.Models.Customer MapTo(Event src)
    {
        var customer = src.Data.Customer;
        var deletedAt = customer.DeletedAt?.ToDateTimeOffset();
        var eventRaisedAt = src.Metadata.Time.ToDateTimeOffset();

        return new Shared.Models.Customer
        {
            Id = customer.Id,
            DeletedAt = deletedAt,
            EventRaisedAt = eventRaisedAt,
            Designation = customer.Designation,
            Title = customer.Title,
            Timezone = customer.Timezone,
            Locale = customer.Locale,
            Name = customer.Name,
            GivenName = customer.GivenName,
            MiddleName = customer.MiddleName,
            FamilyName = customer.FamilyName,
            PhotoUrl = customer.PhotoUrl,
            PhotoUrl24 = customer.PhotoUrl24,
            PhotoUrl32 = customer.PhotoUrl32,
            PhotoUrl48 = customer.PhotoUrl48,
            PhotoUrl72 = customer.PhotoUrl72,
            PhotoUrl192 = customer.PhotoUrl192,
            PhotoUrl512 = customer.PhotoUrl512,
            PhoneNumber = customer.PhoneNumber,
            Type = customer.Type switch
            {
                CustomerType.Guest => Api.Shared.Services.Models.CustomerType.Guest,
                CustomerType.Registered => Api.Shared.Services.Models.CustomerType.Registered,
                _ => throw new ArgumentOutOfRangeException(nameof(customer.Type), customer.Type,
                    $"Unexpected value for {nameof(customer.Type)}: {customer.Type}. Update enum mapping or caller input."),
            },
            Identities =
            [
                .. customer.Identities.Select(item =>
                    new Shared.Models.Identity
                    {
                        Id = item.Id,
                        Email = item.Email.ToSafeString(),
                        EmailVerified = item.EmailVerified,
                        Kind = item.Kind == IdentityKind.ApiKey
                            ? Shared.Models.IdentityKind.ApiKey
                            : Shared.Models.IdentityKind.Provider,
                        ApiKeyCredential = item.Kind == IdentityKind.ApiKey && item.ApiKeyCredential is not null
                            ? new ApiKeyCredential
                            {
                                PublicKeyId = item.ApiKeyCredential.PublicKeyId,
                                Verifier = item.ApiKeyCredential.Verifier,
                                ExpiresAt = item.ApiKeyCredential.ExpiresAt?.ToDateTimeOffset(),
                            }
                            : null,
                    }),
            ],
            DefaultOrganization = string.IsNullOrWhiteSpace(customer.PreferredOrganizationId)
                ? null
                : new Organization
                {
                    Id = customer.PreferredOrganizationId,
                },
            PreferredLocations =
            [
                .. customer.PreferredLocations
                    .Select(item => new Location
                    {
                        Id = item.Id,
                        Organization = new Organization
                        {
                            Id = item.OrganizationId,
                        },
                    }),
            ],
            PreferredResources =
            [
                .. customer.PreferredResources.Select(item =>
                    new Shared.Models.Resource
                    {
                        Id = item.Id,
                        Location = new Location
                        {
                            Id = item.LocationId,
                        },
                    }),
            ],
            PreferredOrganizationTags =
            [
                .. customer.PreferredOrganizationTags.Select(item =>
                    new Shared.Models.OrganizationTag
                    {
                        Id = item.Id,
                        Organization = new Organization
                        {
                            Id = item.OrganizationId,
                        },
                    }),
            ],
        };
    }

    public Organization MapTo(Api.Shared.Clients.Events.Skedular.Organization.V1.Event src)
    {
        var organizationAfterState = src.Data.Organization;
        var deletedAt = organizationAfterState.DeletedAt?.ToDateTimeOffset();
        var eventRaisedAt = src.Metadata.Time.ToDateTimeOffset();

        var organization = new Organization
        {
            Id = organizationAfterState.Id,
            DeletedAt = deletedAt,
            EventRaisedAt = eventRaisedAt,
            CustomDomain = string.IsNullOrWhiteSpace(organizationAfterState.CustomDomain) ? null : organizationAfterState.CustomDomain,
            Name = organizationAfterState.Name,
            ContactEmail = organizationAfterState.ContactEmail,
            ContactPhone = organizationAfterState.ContactPhone,
            RefundNotificationEmails = organizationAfterState.RefundNotificationEmails,
            IsOwnershipVerified = organizationAfterState.IsOwnershipVerified,
            LogoUrl = organizationAfterState.LogoUrl,
            Offering = new Offering
            {
                Id = organizationAfterState.Offering.Id,
                Code = organizationAfterState.Offering.Code.ToOfferingCode(),
                Start = organizationAfterState.Offering.Start.ToDateTimeOffset(),
                End = organizationAfterState.Offering.End.ToDateTimeOffset(),
                PurchasedUserCapacity = organizationAfterState.Offering.HasPurchasedUserCapacity
                    ? organizationAfterState.Offering.PurchasedUserCapacity
                    : null,
                PurchasedLocationCapacity = organizationAfterState.Offering.HasPurchasedLocationCapacity
                    ? organizationAfterState.Offering.PurchasedLocationCapacity
                    : null,
                PurchasedTeamCapacity = organizationAfterState.Offering.HasPurchasedTeamCapacity
                    ? organizationAfterState.Offering.PurchasedTeamCapacity
                    : null,
                CurrentActiveUserCount = int.TryParse(organizationAfterState.Offering.CurrentActiveUserCount, out var currentActiveUserCount)
                    ? currentActiveUserCount
                    : null,
                IsInteractionAllowed = organizationAfterState.Offering.IsInteractionAllowed,
                EntitlementReasonCode = string.IsNullOrWhiteSpace(organizationAfterState.Offering.EntitlementReasonCode)
                    ? null
                    : organizationAfterState.Offering.EntitlementReasonCode,
                ActiveCustomerIds = [.. organizationAfterState.Offering.ActiveCustomerIds],
                SpacesTrialStartedAt = organizationAfterState.Offering.SpacesTrialStartedAt?.ToDateTimeOffset(),
                SpacesTrialEndsAt = organizationAfterState.Offering.SpacesTrialEndsAt?.ToDateTimeOffset(),
                SpacesProductEnabled = organizationAfterState.Offering.SpacesProductEnabled,
                SpacesNextBillingAt = organizationAfterState.Offering.SpacesNextBillingAt?.ToDateTimeOffset(),
                HostCommissionPercentage = Convert.ToDecimal(organizationAfterState.Offering.HostCommissionPercentage),
            },
            Type = organizationAfterState.Type switch
            {
                OrganizationType.Private => Api.Shared.Services.Models.OrganizationType.Private,
                OrganizationType.Marketplace => Api.Shared.Services.Models.OrganizationType.Marketplace,
                OrganizationType.Host => Api.Shared.Services.Models.OrganizationType.Host,
                _ => throw new ArgumentOutOfRangeException(nameof(organizationAfterState.Type), organizationAfterState.Type,
                    $"Unexpected value for {nameof(organizationAfterState.Type)}: {organizationAfterState.Type}. Update enum mapping or caller input."),
            },
            BillingCycle = organizationAfterState.BillingCycle switch
            {
                OrganizationBillingCycle.Weekly => Api.Shared.Services.Models.OrganizationBillingCycle.Weekly,
                OrganizationBillingCycle.Fortnightly => Api.Shared.Services.Models.OrganizationBillingCycle.Fortnightly,
                OrganizationBillingCycle.Monthly => Api.Shared.Services.Models.OrganizationBillingCycle.Monthly,
                _ => throw new ArgumentOutOfRangeException(nameof(organizationAfterState.BillingCycle), organizationAfterState.BillingCycle,
                    $"Unexpected value for {nameof(organizationAfterState.BillingCycle)}: {organizationAfterState.BillingCycle}. Update enum mapping or caller input."),
            },
        };

        organization.OrganizationMembers =
        [
            .. organizationAfterState.Members.Select(item => new Shared.Models.OrganizationMember
            {
                Id = item.Id,
                Role = item.Role switch
                {
                    OrganizationMemberRole.Owner => Api.Shared.Services.Models.OrganizationMemberRole.Owner,
                    OrganizationMemberRole.Administrator => Api.Shared.Services.Models.OrganizationMemberRole.Administrator,
                    OrganizationMemberRole.Member => Api.Shared.Services.Models.OrganizationMemberRole.Member,
                    _ => throw new ArgumentOutOfRangeException(nameof(item.Role), item.Role,
                        $"Unexpected value for {nameof(item.Role)}: {item.Role}. Update enum mapping or caller input."),
                },
                Status = item.Status switch
                {
                    OrganizationMemberStatus.Active => Api.Shared.Services.Models.OrganizationMemberStatus.Active,
                    OrganizationMemberStatus.Inactive => Api.Shared.Services.Models.OrganizationMemberStatus.Inactive,
                    _ => throw new ArgumentOutOfRangeException(nameof(item.Status), item.Status,
                        $"Unexpected value for {nameof(item.Status)}: {item.Status}. Update enum mapping or caller input."),
                },
                Customer = new Shared.Models.Customer
                {
                    Id = item.CustomerId,
                },
                Organization = organization,
            }),
        ];

        organization.Tags =
        [
            .. organizationAfterState.Tags.Select(item => new Shared.Models.OrganizationTag
            {
                Id = item.Id,
                DeletedAt = deletedAt,
                EventRaisedAt = eventRaisedAt,
                Name = item.Name.ToSafeString(),
                Type = item.Type.ToNullableOrganizationTagType(),
                Color = item.Color.ToSafeString(),
                Organization = organization,
            }),
        ];

        organization.OrganizationSsoSettings = organizationAfterState.SsoSettings is null
            ? null
            : new OrganizationSsoSetting
            {
                Id = organizationAfterState.SsoSettings.Id,
                EventRaisedAt = eventRaisedAt,
                EntityId = organizationAfterState.SsoSettings.EntityId,
                LoginUrl = organizationAfterState.SsoSettings.LoginUrl,
                AppFederationMetadataUrl = organizationAfterState.SsoSettings.AppFederationMetadataUrl,
                IsActive = organizationAfterState.SsoSettings.IsActive,
                Organization = organization,
            };

        return organization;
    }

    public Location MapTo(Api.Shared.Clients.Events.Skedular.Location.V1.Event src)
    {
        var locationAfterState = src.Data.Location;
        var deletedAt = locationAfterState.DeletedAt?.ToDateTimeOffset();
        var eventRaisedAt = src.Metadata.Time.ToDateTimeOffset();

        var location = new Location
        {
            Id = locationAfterState.Id,
            DeletedAt = deletedAt,
            EventRaisedAt = eventRaisedAt,
            Name = locationAfterState.Name.ToSafeString(),
            Timezone = locationAfterState.Timezone.ToSafeString(),
            Type = locationAfterState.Type switch
            {
                LocationType.Private => Api.Shared.Services.Models.LocationType.Private,
                LocationType.Marketplace => Api.Shared.Services.Models.LocationType.Marketplace,
                _ => throw new ArgumentOutOfRangeException(nameof(locationAfterState.Type), locationAfterState.Type,
                    $"Unexpected value for {nameof(locationAfterState.Type)}: {locationAfterState.Type}. Update enum mapping or caller input."),
            },
            OpeningHours = MapTo(locationAfterState.OpeningHours),
            Organization = new Organization
            {
                Id = locationAfterState.OrganizationId,
            },
        };

        location.OrganizationTags =
        [
            .. locationAfterState.TagIds
                .Select(item => new Shared.Models.OrganizationTag
                {
                    Id = item,
                    Organization = location.Organization,
                }),
        ];

        var resourceOrganizationTags = locationAfterState.Resources
            .SelectMany(item => item.TagIds)
            .Select(item => new Shared.Models.OrganizationTag
            {
                Id = item,
                Organization = location.Organization,
            });

        location.Resources =
        [
            .. locationAfterState.Resources.Select(item => new Shared.Models.Resource
            {
                Id = item.Id,
                DeletedAt = deletedAt,
                EventRaisedAt = eventRaisedAt,
                Name = item.Name.ToSafeString(),
                Color = item.Color.ToSafeString(),
                Inactive = item.Inactive,
                RequireBookingApproval = item.RequireBookingApproval,
                Capacity = item.Capacity,
                IsAvailableHoursOverridden = item.IsAvailableHoursOverridden,
                AvailableHours = item.AvailableHours is null ? null : MapTo(item.AvailableHours),
                OrganizationTags = [.. resourceOrganizationTags.Where(tag => item.TagIds.Contains(tag.Id))],
                Location = location,
            }),
        ];

        return location;
    }

    public Team MapTo(Api.Shared.Clients.Events.Skedular.Team.V1.Event src)
    {
        var teamAfterState = src.Data.Team;
        var deletedAt = teamAfterState.DeletedAt?.ToDateTimeOffset();
        var eventRaisedAt = src.Metadata.Time.ToDateTimeOffset();

        var team = new Team
        {
            Id = teamAfterState.Id,
            DeletedAt = deletedAt,
            EventRaisedAt = eventRaisedAt,
            Organization = new Organization
            {
                Id = teamAfterState.OrganizationId,
            },
        };

        team.TeamMembers =
        [
            .. teamAfterState.Members.Select(item => new Shared.Models.TeamMember
            {
                Id = item.Id,
                DeletedAt = deletedAt,
                EventRaisedAt = eventRaisedAt,
                Role = item.Role switch
                {
                    Role.Owner => TeamMemberRole.Owner,
                    Role.Administrator => TeamMemberRole.Administrator,
                    Role.Member => TeamMemberRole.Member,
                    _ => throw new ArgumentOutOfRangeException(nameof(item.Role), item.Role,
                        $"Unexpected value for {nameof(item.Role)}: {item.Role}. Update enum mapping or caller input."),
                },
                Status = item.Status switch
                {
                    Status.Active => TeamMemberStatus.Active,
                    Status.Inactive => TeamMemberStatus.Inactive,
                    _ => throw new ArgumentOutOfRangeException(nameof(item.Status), item.Status,
                        $"Unexpected value for {nameof(item.Status)}: {item.Status}. Update enum mapping or caller input."),
                },
                Customer = new Shared.Models.Customer
                {
                    Id = item.CustomerId,
                },
                Team = team,
            }),
        ];

        return team;
    }

    public Shared.Database.Entities.Organization MergeToEntity(Organization src, Shared.Database.Entities.Organization dest)
    {
        dest.Id = src.Id;
        dest.EventRaisedAt = src.EventRaisedAt;
        dest.CustomDomain = src.CustomDomain;
        dest.Name = src.Name;
        dest.ContactEmail = src.ContactEmail;
        dest.ContactPhone = src.ContactPhone;
        dest.RefundNotificationEmails = [.. src.RefundNotificationEmails];
        dest.IsOwnershipVerified = src.IsOwnershipVerified;
        dest.LogoUrl = src.LogoUrl;
        dest.Offering = src.Offering;
        dest.Type = src.Type.ToOrganizationType();
        dest.BillingCycle = src.BillingCycle.ToOrganizationBillingCycle();
        return dest;
    }

    public Product MapTo(Api.Shared.Clients.Events.Skedular.Marketplace.V1.Event src)
    {
        var productAfterState = src.Data.Product;
        var deletedAt = productAfterState.DeletedAt?.ToDateTimeOffset();
        var eventRaisedAt = src.Metadata.Time.ToDateTimeOffset();

        var product = new Product
        {
            Id = productAfterState.Id,
            DeletedAt = deletedAt,
            EventRaisedAt = eventRaisedAt,
            Organization = new Organization
            {
                Id = productAfterState.OrganizationId,
            },
        };

        product.ProductVersions = new List<ProductVersion>
        {
            MapTo(productAfterState.LatestProductVersion, product),
        };

        return product;
    }

    public Shared.Database.Entities.Product MergeToEntity(
        Product src,
        Shared.Database.Entities.Product dest,
        Shared.Database.Entities.Organization organization,
        IEnumerable<Shared.Database.Entities.ProductVersion> productVersions)
    {
        dest.Id = src.Id;
        dest.EventRaisedAt = src.EventRaisedAt;
        dest.Organization = organization;
        dest.ProductVersions = [.. productVersions];
        return dest;
    }

    public Shared.Database.Entities.ProductVersion MergeToEntity(
        ProductVersion src,
        Shared.Database.Entities.ProductVersion dest,
        Shared.Database.Entities.Product product,
        IEnumerable<OrganizationTag> organizationTags)
    {
        dest.Id = src.Id;
        dest.Type = src.Type.ToProductType();
        dest.Currency = src.Currency.ToCurrency();
        dest.ListingMetadata = src.ListingMetadata;
        dest.Product = product;
        dest.OrganizationTags = [.. organizationTags];
        dest.PricingOptions = [.. src.PricingOptions];
        return dest;
    }

    public Shared.Database.Entities.Location MergeToEntity(
        Location src,
        Shared.Database.Entities.Location dest,
        Shared.Database.Entities.Organization organization,
        IEnumerable<OrganizationTag> organizationTags)
    {
        dest.Id = src.Id;
        dest.EventRaisedAt = src.EventRaisedAt;
        dest.Name = src.Name;
        dest.Timezone = src.Timezone;
        dest.Type = src.Type.ToLocationType();
        dest.OpeningHours = src.OpeningHours;
        dest.Organization = organization;
        dest.OrganizationTags = [.. organizationTags];
        return dest;
    }

    public Shared.Database.Entities.Team MergeToEntity(
        Team src,
        Shared.Database.Entities.Team dest,
        Shared.Database.Entities.Organization organization)
    {
        dest.Id = src.Id;
        dest.EventRaisedAt = src.EventRaisedAt;
        dest.Organization = organization;
        return dest;
    }

    public OrganizationMember MapToEntity(
        Shared.Models.OrganizationMember src,
        Shared.Database.Entities.Organization organization,
        Customer customer) => MergeToEntity(src, new OrganizationMember(), organization, customer);

    public OrganizationMember MergeToEntity(
        Shared.Models.OrganizationMember src,
        OrganizationMember dest,
        Shared.Database.Entities.Organization organization,
        Customer customer)
    {
        dest.Id = src.Id;
        dest.EventRaisedAt = src.EventRaisedAt;
        dest.Role = src.Role.ToNullableOrganizationMemberRole();
        dest.Status = src.Status.ToOrganizationMemberStatus();
        dest.Organization = organization;
        dest.Customer = customer;
        return dest;
    }

    public TeamMember MapToEntity(Shared.Models.TeamMember src, Shared.Database.Entities.Team team, Customer customer) =>
        MergeToEntity(src, new TeamMember(), team, customer);

    public TeamMember MergeToEntity(
        Shared.Models.TeamMember src,
        TeamMember dest,
        Shared.Database.Entities.Team team,
        Customer customer)
    {
        dest.Id = src.Id;
        dest.EventRaisedAt = src.EventRaisedAt;
        dest.Role = src.Role.ToNullableTeamMemberRole();
        dest.Status = src.Status.ToTeamMemberStatus();
        dest.Team = team;
        dest.Customer = customer;
        return dest;
    }

    public Resource MapToEntity(
        Shared.Models.Resource src,
        Shared.Database.Entities.Location location,
        IEnumerable<OrganizationTag> organizationTags) =>
        MergeToEntity(src, new Resource(), location, organizationTags);

    public Resource MergeToEntity(
        Shared.Models.Resource src,
        Resource dest,
        Shared.Database.Entities.Location? location,
        IEnumerable<OrganizationTag> organizationTags)
    {
        dest.Id = src.Id;
        dest.EventRaisedAt = src.EventRaisedAt;
        dest.Name = src.Name;
        dest.Color = src.Color;
        dest.Inactive = src.Inactive;
        dest.RequireBookingApproval = src.RequireBookingApproval;
        dest.Capacity = src.Capacity;
        dest.IsAvailableHoursOverridden = src.IsAvailableHoursOverridden;
        dest.AvailableHours = src.AvailableHours;
        dest.Location = location;
        dest.OrganizationTags = [.. organizationTags];
        return dest;
    }

    public Customer MergeToEntity(
        Shared.Models.Customer src,
        Customer dest,
        IEnumerable<Identity> identities,
        Shared.Database.Entities.Organization? defaultOrganization,
        IReadOnlyList<Shared.Database.Entities.Location> preferredLocations,
        IReadOnlyList<Resource> preferredResources,
        IEnumerable<OrganizationTag> preferredOrganizationTags)
    {
        dest.Id = src.Id;
        dest.Name = src.Name;
        dest.Designation = src.Designation;
        dest.Title = src.Title;
        dest.Timezone = src.Timezone;
        dest.Locale = src.Locale;
        dest.GivenName = src.GivenName;
        dest.MiddleName = src.MiddleName;
        dest.FamilyName = src.FamilyName;
        dest.PhotoUrl = src.PhotoUrl;
        dest.PhotoUrl24 = src.PhotoUrl24;
        dest.PhotoUrl32 = src.PhotoUrl32;
        dest.PhotoUrl48 = src.PhotoUrl48;
        dest.PhotoUrl72 = src.PhotoUrl72;
        dest.PhotoUrl192 = src.PhotoUrl192;
        dest.PhotoUrl512 = src.PhotoUrl512;
        dest.PhoneNumber = src.PhoneNumber;
        dest.Type = src.Type.ToNullableCustomerType();
        dest.Identities = [.. identities];
        dest.DefaultOrganization = defaultOrganization;
        dest.PreferredLocations = [.. preferredLocations];
        dest.PreferredResources = [.. preferredResources];
        dest.PreferredOrganizationTags = [.. preferredOrganizationTags];
        return dest;
    }

    public Identity MapToEntity(Shared.Models.Identity src, Customer? customer) => MergeToEntity(src, new Identity(), customer);

    public Identity MergeToEntity(Shared.Models.Identity src, Identity dest, Customer? customer)
    {
        dest.Id = src.Id;
        dest.Email = src.Email;
        dest.EmailVerified = src.EmailVerified;
        dest.Kind = src.Kind.ToIdentityKindValue();
        if (src.ApiKeyCredential is null)
        {
            dest.ApiKeyCredential = null;
        }
        else
        {
            var credential = dest.ApiKeyCredential ?? new Shared.Database.Entities.ApiKeyCredential
            {
                IdentityId = src.Id,
                Identity = dest,
            };
            credential.PublicKeyId = src.ApiKeyCredential.PublicKeyId;
            credential.Verifier = src.ApiKeyCredential.Verifier;
            credential.ExpiresAt = src.ApiKeyCredential.ExpiresAt;
            dest.ApiKeyCredential = credential;
        }

        if (customer is not null)
        {
            dest.Customer = customer;
        }

        return dest;
    }

    public OrganizationTag MergeToEntity(Shared.Models.OrganizationTag src, OrganizationTag dest, Shared.Database.Entities.Organization organization)
    {
        dest.Id = src.Id;
        dest.EventRaisedAt = src.EventRaisedAt;
        dest.Name = src.Name;
        dest.Type = src.Type.ToNullableOrganizationTagType();
        dest.Color = src.Color;
        dest.Organization = organization;
        return dest;
    }

    public Shared.Database.Entities.OrganizationSsoSetting MapTo(OrganizationSsoSetting src, Shared.Database.Entities.Organization organization) =>
        MergeTo(src, new Shared.Database.Entities.OrganizationSsoSetting(), organization);

    public Shared.Database.Entities.OrganizationSsoSetting MergeTo(
        OrganizationSsoSetting src,
        Shared.Database.Entities.OrganizationSsoSetting dest,
        Shared.Database.Entities.Organization organization)
    {
        dest.Id = src.Id;
        dest.EventRaisedAt = src.EventRaisedAt;
        dest.EntityId = src.EntityId;
        dest.LoginUrl = src.LoginUrl;
        dest.AppFederationMetadataUrl = src.AppFederationMetadataUrl;
        dest.IsActive = src.IsActive;
        dest.Organization = organization;

        return dest;
    }

    public OrganizationTag MapToEntity(Shared.Models.OrganizationTag src, Shared.Database.Entities.Organization organization) =>
        MergeToEntity(src, new OrganizationTag(), organization);

    private static OpeningHours MapTo(Api.Shared.Clients.Events.Skedular.Location.V1.OpeningHours src) =>
        new(
            MapTo(src.WeekOpeningHours),
            [.. src.ClosedDates.Select(item => item.ToDateTimeOffset())],
            src.DatesWithVariedOpeningHours.ToDictionary(item => item.Date.ToDateTimeOffset(), item => MapTo(item.OpeningHoursDetails)));

    private static WeekOpeningHours MapTo(Api.Shared.Clients.Events.Skedular.Location.V1.WeekOpeningHours src) =>
        new(
            MapTo(src.Monday),
            MapTo(src.Tuesday),
            MapTo(src.Wednesday),
            MapTo(src.Thursday),
            MapTo(src.Friday),
            MapTo(src.Saturday),
            MapTo(src.Sunday));

    private static OpeningHoursDetails MapTo(Api.Shared.Clients.Events.Skedular.Location.V1.OpeningHoursDetails src) =>
        new(
            src.Closed,
            src.OpenAllDay,
            string.IsNullOrWhiteSpace(src.From) ? null : TimeOnly.Parse(src.From),
            string.IsNullOrWhiteSpace(src.Until) ? null : TimeOnly.Parse(src.Until));

    private static ProductVersion MapTo(Api.Shared.Clients.Events.Skedular.Marketplace.V1.ProductVersion src, Product product) =>
        new()
        {
            Id = src.Id,
            Type = MapTo(src.Type),
            Currency = MapTo(src.Currency),
            ListingMetadata = MapTo(src.ListingMetadata),
            OrganizationTags =
            [
                .. src.TagIds.Select(item => new Shared.Models.OrganizationTag
                {
                    Id = item,
                }),
            ],
            Product = product,
            PricingOptions = [.. MapTo(src.PricingOptions)],
        };

    private static IEnumerable<Api.Shared.Services.Models.ProductPricing> MapTo(IEnumerable<ProductPricing> src) =>
        src.Select(MapTo);

    private static Api.Shared.Services.Models.ProductPricing MapTo(ProductPricing src) =>
        new(
            src.Id,
            src.Index,
            MapTo(src.ListingMetadata),
            MapTo(src.MembershipTerm),
            Convert.ToDecimal(src.Price),
            src.IsTaxInclusive,
            src.SupportsSubscriptionAutoRenewal,
            [.. MapTo(src.AcceptedBookingPaymentMethods)],
            MapTo(src.BillingMode),
            src.MinDurationMinutes.FromNullInt(),
            src.MaxDurationMinutes.FromNullInt(),
            src.MaxAllowedResourcesLockTimePaidViaCard,
            src.MaxAllowedResourcesLockTimePaidViaBankTransfer,
            src.NumberOfResourcesToBook,
            MapTo(src.CancellationPolicyType),
            [.. MapTo(src.CancellationRefundRules)],
            [.. src.AvailableDays.Select(item => item.ToDayOfWeek())],
            src.RequiredDaysPerWeek.FromNullInt(),
            src.FulfillmentType == ProductPricingFulfillmentType.Entitlement
                ? Api.Shared.Services.Models.ProductPricingFulfillmentType.Entitlement
                : Api.Shared.Services.Models.ProductPricingFulfillmentType.Reservation,
            src.EntitlementCreditQuantity.FromNullInt(),
            src.EntitlementValidityDays.FromNullInt());

    private static ProductPricingCancellationPolicyType MapTo(
        Api.Shared.Clients.Events.Skedular.Marketplace.V1.ProductPricingCancellationPolicyType src) =>
        src switch
        {
            Api.Shared.Clients.Events.Skedular.Marketplace.V1.ProductPricingCancellationPolicyType.NotSet =>
                ProductPricingCancellationPolicyType.NotSet,
            Api.Shared.Clients.Events.Skedular.Marketplace.V1.ProductPricingCancellationPolicyType.NoCancellation =>
                ProductPricingCancellationPolicyType.NoCancellation,
            Api.Shared.Clients.Events.Skedular.Marketplace.V1.ProductPricingCancellationPolicyType.FullRefundBeforeCutoff =>
                ProductPricingCancellationPolicyType.FullRefundBeforeCutoff,
            Api.Shared.Clients.Events.Skedular.Marketplace.V1.ProductPricingCancellationPolicyType.TieredRefund =>
                ProductPricingCancellationPolicyType.TieredRefund,
            _ => throw new ArgumentOutOfRangeException(nameof(src), src,
                $"Unexpected value for {nameof(src)}: {src}. Update enum mapping or caller input."),
        };

    private static IEnumerable<ProductPricingCancellationRefundRule> MapTo(
        IEnumerable<Api.Shared.Clients.Events.Skedular.Marketplace.V1.ProductPricingCancellationRefundRule> src) => src.Select(MapTo);

    private static ProductPricingCancellationRefundRule MapTo(
        Api.Shared.Clients.Events.Skedular.Marketplace.V1.ProductPricingCancellationRefundRule src) =>
        new(src.MinutesBefore, src.RefundPercentage);

    private static MembershipTerm MapTo(Api.Shared.Clients.Events.Skedular.Marketplace.V1.MembershipTerm src) =>
        src switch
        {
            Api.Shared.Clients.Events.Skedular.Marketplace.V1.MembershipTerm.NotSet => MembershipTerm.NotSet,
            Api.Shared.Clients.Events.Skedular.Marketplace.V1.MembershipTerm.Daily => MembershipTerm.Daily,
            Api.Shared.Clients.Events.Skedular.Marketplace.V1.MembershipTerm.Weekly => MembershipTerm.Weekly,
            Api.Shared.Clients.Events.Skedular.Marketplace.V1.MembershipTerm.Fortnightly => MembershipTerm.Fortnightly,
            Api.Shared.Clients.Events.Skedular.Marketplace.V1.MembershipTerm.Monthly => MembershipTerm.Monthly,
            Api.Shared.Clients.Events.Skedular.Marketplace.V1.MembershipTerm.TwoMonths => MembershipTerm.TwoMonths,
            Api.Shared.Clients.Events.Skedular.Marketplace.V1.MembershipTerm.Quarterly => MembershipTerm.Quarterly,
            Api.Shared.Clients.Events.Skedular.Marketplace.V1.MembershipTerm.FourMonths => MembershipTerm.FourMonths,
            Api.Shared.Clients.Events.Skedular.Marketplace.V1.MembershipTerm.FiveMonths => MembershipTerm.FiveMonths,
            Api.Shared.Clients.Events.Skedular.Marketplace.V1.MembershipTerm.SixMonths => MembershipTerm.SixMonths,
            Api.Shared.Clients.Events.Skedular.Marketplace.V1.MembershipTerm.Yearly => MembershipTerm.Yearly,
            _ => throw new ArgumentOutOfRangeException(nameof(src), src,
                $"Unexpected value for {nameof(src)}: {src}. Update enum mapping or caller input."),
        };

    private static Api.Shared.Services.Models.ProductPricingBillingMode MapTo(ProductPricingBillingMode src) =>
        src switch
        {
            ProductPricingBillingMode.NotSet => Api.Shared.Services.Models.ProductPricingBillingMode.NotSet,
            ProductPricingBillingMode.Upfront => Api.Shared.Services.Models.ProductPricingBillingMode.Upfront,
            ProductPricingBillingMode.InArrears => Api.Shared.Services.Models.ProductPricingBillingMode.InArrears,
            _ => throw new ArgumentOutOfRangeException(nameof(src), src,
                $"Unexpected value for {nameof(src)}: {src}. Update enum mapping or caller input."),
        };

    private static IEnumerable<Api.Shared.Services.Models.PaymentMethod> MapTo(IEnumerable<PaymentMethod> src) =>
        src.Select(MapTo);

    private static Api.Shared.Services.Models.PaymentMethod MapTo(PaymentMethod src) =>
        src switch
        {
            PaymentMethod.Card => Api.Shared.Services.Models.PaymentMethod.Card,
            PaymentMethod.BankTransfer => Api.Shared.Services.Models.PaymentMethod.BankTransfer,
            _ => throw new ArgumentOutOfRangeException(nameof(src), src,
                $"Unexpected value for {nameof(src)}: {src}. Update enum mapping or caller input."),
        };

    private static Api.Shared.Services.Models.Currency MapTo(Currency src) =>
        src switch
        {
            Currency.Nzd => Api.Shared.Services.Models.Currency.Nzd,
            Currency.Usd => Api.Shared.Services.Models.Currency.Usd,
            _ => throw new ArgumentOutOfRangeException(nameof(src), src,
                $"Unexpected value for {nameof(src)}: {src}. Update enum mapping or caller input."),
        };

    private static ListingMetadata MapTo(Api.Shared.Clients.Events.Skedular.Marketplace.V1.ListingMetadata src) =>
        new(src.About.ToSafeString(), src.Title.ToSafeString(), src.SubTitle.ToSafeString(), src.IncludedFeatures);

    private static Api.Shared.Services.Models.ProductType MapTo(ProductType src) =>
        src switch
        {
            ProductType.Resource => Api.Shared.Services.Models.ProductType.Resource,
            ProductType.Event => Api.Shared.Services.Models.ProductType.Event,
            _ => throw new ArgumentOutOfRangeException(nameof(src), src,
                $"Unexpected value for {nameof(src)}: {src}. Update enum mapping or caller input."),
        };
}
