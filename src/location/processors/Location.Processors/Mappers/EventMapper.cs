using Api.Shared.Services.Models;
using Api.Shared.Services.Offering;
using Enterprise.Shared;
using Location.Shared.Models;
using Customer = Location.Shared.Models.Customer;
using CustomerType = Api.Shared.Clients.Events.Skedular.Customer.V1.CustomerType;
using Event = Api.Shared.Clients.Events.Skedular.Customer.V1.Event;
using Identity = Location.Shared.Database.Entities.Identity;
using IdentityKind = Api.Shared.Clients.Events.Skedular.Customer.V1.IdentityKind;
using Offering = Api.Shared.Services.Models.Offering;
using Organization = Location.Shared.Models.Organization;
using OrganizationMember = Location.Shared.Database.Entities.OrganizationMember;
using OrganizationMemberRole = Api.Shared.Clients.Events.Skedular.Organization.V1.OrganizationMemberRole;
using OrganizationMemberStatus = Api.Shared.Clients.Events.Skedular.Organization.V1.OrganizationMemberStatus;
using OrganizationSsoSetting = Location.Shared.Database.Entities.OrganizationSsoSetting;
using OrganizationTag = Location.Shared.Database.Entities.OrganizationTag;
using OrganizationType = Api.Shared.Clients.Events.Skedular.Organization.V1.OrganizationType;
using ProductType = Api.Shared.Clients.Events.Skedular.Marketplace.V1.ProductType;
using ProductVersion = Location.Shared.Database.Entities.ProductVersion;


namespace Location.Processors.Mappers;

public interface IEventMapper
{
    Customer MapTo(Event src);
    Organization MapTo(Api.Shared.Clients.Events.Skedular.Organization.V1.Event src);
    Shared.Database.Entities.Customer MergeToEntity(Customer src, Shared.Database.Entities.Customer dest, IEnumerable<Identity> identities);
    Identity MapToEntity(Shared.Models.Identity src, Shared.Database.Entities.Customer? customer);
    Identity MergeToEntity(Shared.Models.Identity src, Identity dest, Shared.Database.Entities.Customer? customer);

    Shared.Database.Entities.Organization MergeToEntity(Organization src, Shared.Database.Entities.Organization dest);

    OrganizationMember MapToEntity(
        Shared.Models.OrganizationMember src,
        Shared.Database.Entities.Organization organization,
        Shared.Database.Entities.Customer customer);

    OrganizationMember MergeToEntity(
        Shared.Models.OrganizationMember src,
        OrganizationMember dest,
        Shared.Database.Entities.Organization organization,
        Shared.Database.Entities.Customer customer);

    OrganizationTag MapToEntity(Shared.Models.OrganizationTag src, Shared.Database.Entities.Organization organization);
    OrganizationTag MergeToEntity(Shared.Models.OrganizationTag src, OrganizationTag dest, Shared.Database.Entities.Organization organization);
    OrganizationSsoSetting MapTo(Shared.Models.OrganizationSsoSetting src, Shared.Database.Entities.Organization organization);

    OrganizationSsoSetting MergeTo(
        Shared.Models.OrganizationSsoSetting src,
        OrganizationSsoSetting dest,
        Shared.Database.Entities.Organization organization);

    Product MapTo(Api.Shared.Clients.Events.Skedular.Marketplace.V1.Event src);

    Shared.Database.Entities.Product MergeToEntity(
        Product src,
        Shared.Database.Entities.Product dest,
        Shared.Database.Entities.Organization organization,
        IEnumerable<ProductVersion> productVersions);

    ProductVersion MergeToEntity(
        Shared.Models.ProductVersion src,
        ProductVersion dest,
        Shared.Database.Entities.Product product,
        IEnumerable<OrganizationTag> organizationTags);
}

public class EventMapper : IEventMapper
{
    public Customer MapTo(Event src)
    {
        var customer = src.Data.Customer;
        var deletedAt = customer.DeletedAt?.ToDateTimeOffset();
        var eventRaisedAt = src.Metadata.Time.ToDateTimeOffset();

        return new Customer
        {
            Id = customer.Id,
            DeletedAt = deletedAt,
            EventRaisedAt = eventRaisedAt,
            Type = customer.Type switch
            {
                CustomerType.Guest => Api.Shared.Services.Models.CustomerType.Guest,
                CustomerType.Registered => Api.Shared.Services.Models.CustomerType.Registered,
                _ => throw new ArgumentOutOfRangeException(null,
                    "Unexpected value encountered. Update enum mapping or caller input to include this case."),
            },
            Identities =
            [
                .. customer.Identities
                    .Select(item => new Shared.Models.Identity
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
            },
            Type = organizationAfterState.Type switch
            {
                OrganizationType.Private => Api.Shared.Services.Models.OrganizationType.Private,
                OrganizationType.Marketplace => Api.Shared.Services.Models.OrganizationType.Marketplace,
                OrganizationType.Host => Api.Shared.Services.Models.OrganizationType.Host,
                _ => throw new ArgumentOutOfRangeException(null,
                    "Unexpected value encountered. Update enum mapping or caller input to include this case."),
            },
            IsOwnershipVerified = organizationAfterState.IsOwnershipVerified,
        };

        organization.Tags =
        [
            .. organizationAfterState.Tags.Select(item => new Shared.Models.OrganizationTag
            {
                Id = item.Id,
                DeletedAt = deletedAt,
                EventRaisedAt = eventRaisedAt,
                Name = item.Name,
                Type = item.Type.ToNullableOrganizationTagType(),
                Color = item.Color.ToSafeString(),
                Organization = organization,
            }),
        ];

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
                    _ => throw new ArgumentOutOfRangeException(null,
                        "Unexpected value encountered. Update enum mapping or caller input to include this case."),
                },
                Status = item.Status switch
                {
                    OrganizationMemberStatus.Active => Api.Shared.Services.Models.OrganizationMemberStatus.Active,
                    OrganizationMemberStatus.Inactive => Api.Shared.Services.Models.OrganizationMemberStatus.Inactive,
                    _ => throw new ArgumentOutOfRangeException(null,
                        "Unexpected value encountered. Update enum mapping or caller input to include this case."),
                },
                Customer = new Customer
                {
                    Id = item.CustomerId,
                },
                Organization = organization,
            }),
        ];

        organization.OrganizationSsoSettings = organizationAfterState.SsoSettings is null
            ? null
            : new Shared.Models.OrganizationSsoSetting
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

    public Shared.Database.Entities.Customer MergeToEntity(Customer src, Shared.Database.Entities.Customer dest, IEnumerable<Identity> identities)
    {
        dest.Id = src.Id;
        dest.Type = src.Type.ToNullableCustomerType();
        dest.Identities = [.. identities];
        return dest;
    }

    public Identity MapToEntity(Shared.Models.Identity src, Shared.Database.Entities.Customer? customer) =>
        MergeToEntity(src, new Identity(), customer);

    public Identity MergeToEntity(Shared.Models.Identity src, Identity dest, Shared.Database.Entities.Customer? customer)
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

    public Shared.Database.Entities.Organization MergeToEntity(Organization src, Shared.Database.Entities.Organization dest)
    {
        dest.Id = src.Id;
        dest.EventRaisedAt = src.EventRaisedAt;
        dest.CustomDomain = src.CustomDomain;
        dest.Name = src.Name;
        dest.LogoUrl = src.LogoUrl;
        dest.Offering = src.Offering;
        dest.Type = src.Type.ToOrganizationType();
        dest.IsOwnershipVerified = src.IsOwnershipVerified;
        return dest;
    }

    public OrganizationMember MapToEntity(
        Shared.Models.OrganizationMember src,
        Shared.Database.Entities.Organization organization,
        Shared.Database.Entities.Customer customer) =>
        MergeToEntity(src, new OrganizationMember(), organization, customer);

    public OrganizationMember MergeToEntity(
        Shared.Models.OrganizationMember src,
        OrganizationMember dest,
        Shared.Database.Entities.Organization organization,
        Shared.Database.Entities.Customer customer)
    {
        dest.Id = src.Id;
        dest.EventRaisedAt = src.EventRaisedAt;
        dest.Role = src.Role.ToNullableOrganizationMemberRole();
        dest.Status = src.Status.ToOrganizationMemberStatus();
        dest.Organization = organization;
        dest.Customer = customer;
        return dest;
    }

    public OrganizationTag MapToEntity(Shared.Models.OrganizationTag src, Shared.Database.Entities.Organization organization) =>
        MergeToEntity(src, new OrganizationTag(), organization);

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

    public OrganizationSsoSetting MapTo(Shared.Models.OrganizationSsoSetting src, Shared.Database.Entities.Organization organization) =>
        MergeTo(src, new OrganizationSsoSetting(), organization);

    public OrganizationSsoSetting MergeTo(
        Shared.Models.OrganizationSsoSetting src,
        OrganizationSsoSetting dest,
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
            Inactive = productAfterState.Inactive,
            Organization = new Organization
            {
                Id = productAfterState.OrganizationId,
            },
        };

        product.ProductVersions = new List<Shared.Models.ProductVersion>
        {
            MapTo(productAfterState.LatestProductVersion, product),
        };

        return product;
    }

    public Shared.Database.Entities.Product MergeToEntity(
        Product src,
        Shared.Database.Entities.Product dest,
        Shared.Database.Entities.Organization organization,
        IEnumerable<ProductVersion> productVersions)
    {
        dest.Id = src.Id;
        dest.EventRaisedAt = src.EventRaisedAt;
        dest.Inactive = src.Inactive;
        dest.Organization = organization;
        dest.ProductVersions = [.. productVersions];
        return dest;
    }

    public ProductVersion MergeToEntity(
        Shared.Models.ProductVersion src,
        ProductVersion dest,
        Shared.Database.Entities.Product product,
        IEnumerable<OrganizationTag> organizationTags)
    {
        dest.Id = src.Id;
        dest.Type = src.Type.ToProductType();
        dest.Product = product;
        dest.OrganizationTags = [.. organizationTags];
        return dest;
    }

    private static Shared.Models.ProductVersion MapTo(Api.Shared.Clients.Events.Skedular.Marketplace.V1.ProductVersion src, Product product) =>
        new()
        {
            Id = src.Id,
            Type = MapTo(src.Type),
            OrganizationTags =
            [
                .. src.TagIds.Select(item => new Shared.Models.OrganizationTag
                {
                    Id = item,
                }),
            ],
            Product = product,
        };

    private static Api.Shared.Services.Models.ProductType MapTo(ProductType src) =>
        src switch
        {
            ProductType.Resource => Api.Shared.Services.Models.ProductType.Resource,
            ProductType.Event => Api.Shared.Services.Models.ProductType.Event,
            _ => throw new ArgumentOutOfRangeException(nameof(src), src,
                $"Unexpected value for {nameof(src)}: {src}. Update enum mapping or caller input."),
        };
}
